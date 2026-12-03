using System.Globalization;
using System.Text.Json;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Staff;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Staff;

namespace FootballManager.Infrastructure.Clients;

// The user's club staff, and the game's staff search, through the plugin. The search is worked as the player search is
// (PlayerSearchBridgeClient): its filter is stored, reset, given the role (and employment) rules, then applied, which
// runs the search; the game then fills its results in steps while they're read.
internal sealed class StaffBridgeClient(GameBridge bridge) : IStaffGameClient
{
    private const int Page = 100;
    private const int SettleReads = 20;
    private static readonly TimeSpan SettlePause = TimeSpan.FromSeconds(1.5);

    public async Task<ClubStaff> GetStaffAsync(CancellationToken cancellationToken = default)
    {
        var overview = bridge.GetRecordAsync<BridgeStaffOverviewDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props(StaffConstants.Overview), cancellationToken);
        var members = bridge.GetListAsync<Dictionary<string, JsonElement>>(
            BridgeQuery.FromHuman().WithHumanAndTeam().List(StaffConstants.Members).Props(StaffConstants.MemberProperties),
            cancellationToken,
            gapsExpected: true);

        await Task.WhenAll(overview, members);

        var values = (await overview).Values;

        return new ClubStaff
        {
            Total = values.Total,
            VacanciesSummary = string.IsNullOrWhiteSpace(values.VacanciesSummary) ? null : values.VacanciesSummary.Trim(),
            Departments =
            [
                Department("Coaching", values.CoachingCount, values.CoachingMax, values.CoachingVacancies),
                Department("Medical", values.MedicalCount, values.MedicalMax, values.MedicalVacancies),
                Department("Recruitment", values.RecruitmentCount, values.RecruitmentMax, values.RecruitmentVacancies)
            ],
            Members = (await members).Items.Select(item => Member(item.Values)).Where(member => member.Name.Length > 0).ToList()
        };
    }

    public async Task<(List<StaffMember> Staff, int? Found)> SearchAsync(
        StaffSearchCriteria criteria, int scan, CancellationToken cancellationToken = default)
    {
        await SearchEventAsync(PlayerSearchConstants.StoreEvent, null, cancellationToken);
        await SearchEventAsync(PlayerSearchConstants.ResetEvent, null, cancellationToken);
        await RuleEventAsync(StaffConstants.RoleRule, PlayerSearchConstants.EnableEvent, "true", cancellationToken);
        await RuleEventAsync(StaffConstants.RoleRule, PlayerSearchConstants.ValueEvent, Unsigned(StaffConstants.JobTypes[criteria.Role]), cancellationToken);

        if (criteria.UnemployedOnly)
        {
            await RuleEventAsync(StaffConstants.EmployedRule, PlayerSearchConstants.EnableEvent, "true", cancellationToken);
            await RuleEventAsync(StaffConstants.EmployedRule, PlayerSearchConstants.ValueEvent, Unsigned(StaffConstants.NotEmployed), cancellationToken);
        }

        await SearchEventAsync(PlayerSearchConstants.RestoreEvent, "true", cancellationToken);

        var found = await SettleAsync(cancellationToken);
        var staff = new List<StaffMember>();

        for (var skip = 0; skip < Math.Min(found ?? 0, scan); skip += Page)
        {
            var page = await bridge.GetListAsync<Dictionary<string, JsonElement>>(
                InSearch().List(StaffConstants.Results).Skip(skip).Take(Math.Min(Page, scan - skip)).Props(StaffConstants.MemberProperties),
                cancellationToken,
                gapsExpected: true);

            staff.AddRange(page.Items.Select(item => Member(item.Values)).Where(member => member.Name.Length > 0));
        }

        return (staff, found);
    }

    // The game fills the results in steps as they're read ("Searching..." meanwhile): read their size until it holds.
    private async Task<int?> SettleAsync(CancellationToken cancellationToken)
    {
        int? previous = null;
        var steady = 0;

        for (var read = 0; read < SettleReads; read++)
        {
            await Task.Delay(SettlePause, cancellationToken);

            var size = (await bridge.GetListAsync<Dictionary<string, JsonElement>>(
                InSearch().List(StaffConstants.Results).Take(0).Props([GameConstants.UniqueId]), cancellationToken, gapsExpected: true)).Total;

            steady = size == previous ? steady + 1 : 0;
            previous = size;

            if (steady >= 2)
            {
                break;
            }
        }

        return previous;
    }

    private static StaffDepartment Department(string name, int? count, int? max, BridgeStaffVacanciesDto? vacancies)
    {
        return new StaffDepartment
        {
            Name = name,
            Count = count,
            MaxAllowed = max,
            Vacancies = (vacancies?.Vacancies ?? [])
                .Where(vacancy => !string.IsNullOrWhiteSpace(vacancy.Role))
                .Select(vacancy => new StaffVacancy { Role = vacancy.Role!.Trim(), Count = vacancy.Count ?? 1 })
                .ToList()
        };
    }

    private static StaffMember Member(Dictionary<string, JsonElement> values)
    {
        var attributes = new Dictionary<string, int>();

        foreach (var (name, property) in StaffConstants.Attributes)
        {
            if (Int(values, property) is { } value and > 0)
            {
                attributes[name] = value;
            }
        }

        return new StaffMember
        {
            Id = Int(values, GameConstants.UniqueId),
            Name = Text(values, StaffConstants.Name) ?? string.Empty,
            Age = Int(values, StaffConstants.Age),
            Job = Text(values, StaffConstants.Job),
            Club = Text(values, StaffConstants.Club),
            Nation = Text(values, StaffConstants.Nation),
            Roles = Roles(values),
            Attributes = attributes
        };
    }

    // Every role the game rates him for, once each at his best rating, best first.
    private static List<StaffRoleRating> Roles(Dictionary<string, JsonElement> values)
    {
        if (!values.TryGetValue(StaffConstants.Roles, out var groups) || groups.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        var best = new Dictionary<string, int>();

        foreach (var group in groups.EnumerateObject().Where(group => group.Value.ValueKind == JsonValueKind.Array))
        {
            foreach (var role in group.Value.EnumerateArray().Where(role => role.ValueKind == JsonValueKind.Object))
            {
                if (role.TryGetProperty("JobString", out var job) && job.ValueKind == JsonValueKind.String &&
                    role.TryGetProperty("PropertyValue", out var rating) && rating.TryGetInt32(out var value) &&
                    job.GetString() is { Length: > 0 } label)
                {
                    best[label] = Math.Max(best.GetValueOrDefault(label), value);
                }
            }
        }

        // 1 is the game's floor (not suited): left out.
        return best
            .Where(role => role.Value > 1)
            .OrderByDescending(role => role.Value)
            .ThenBy(role => role.Key, StringComparer.Ordinal)
            .Select(role => new StaffRoleRating { Role = role.Key, Rating = role.Value })
            .ToList();
    }

    private static int? Int(Dictionary<string, JsonElement> values, string key)
    {
        return values.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
            ? number
            : null;
    }

    private static string? Text(Dictionary<string, JsonElement> values, string key)
    {
        return values.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.String &&
               value.GetString() is { } text && !string.IsNullOrWhiteSpace(text)
            ? text.Trim()
            : null;
    }

    private Task SearchEventAsync(string searchEvent, string? data, CancellationToken cancellationToken)
    {
        return bridge.WriteAsync<JsonElement>(
            InSearch().Base(PlayerSearchConstants.Search)
                .ToWrite("/native", ("event", searchEvent), data is null ? ("data", "null") : ("field", $"Data:{data}"), ("template", "none")),
            cancellationToken);
    }

    private Task RuleEventAsync(string rule, string ruleEvent, string data, CancellationToken cancellationToken)
    {
        return bridge.WriteAsync<JsonElement>(
            InSearch().Base(rule).ToWrite("/native",
                ("event", ruleEvent), ("field", $"Data:{data}"), ("template", "none"), ("hold", PlayerSearchConstants.HoldMs)),
            cancellationToken);
    }

    public async Task<StaffShortlistMenu?> GetShortlistMenuAsync(int staffId, CancellationToken cancellationToken = default)
    {
        Dictionary<string, JsonElement>? actions;

        try
        {
            actions = (await bridge.GetRecordAsync<Dtos.Scouting.BridgeActionsDto>(
                OnStaff(BridgeQuery.FromGame(), staffId).Props([ScoutingConstants.Actions]), cancellationToken)).Values.Actions;
        }
        catch (GameUnavailableException exception) when (exception.Message.Contains(StaffConstants.Results, StringComparison.Ordinal) &&
                                                           (exception.Message.Contains("nothing has", StringComparison.Ordinal) ||
                                                            exception.Message.Contains("No item of", StringComparison.Ordinal)))
        {
            return null;
        }

        var menu = new StaffShortlistMenu
        {
            CanAdd = actions?.ContainsKey(ActionKey(StaffConstants.AddToShortlistAction)) == true,
            IsShortlisted = actions?.ContainsKey(ActionKey(StaffConstants.RemoveFromShortlistAction)) == true
        };

        var name = await bridge.GetRecordAsync<Dictionary<string, JsonElement>>(
            InSearch().Base($"{StaffConstants.Results}[{GameConstants.UniqueId}={staffId.ToString(CultureInfo.InvariantCulture)}]")
                .Props([StaffConstants.Name]),
            cancellationToken);
        menu.Name = Text(name.Values, StaffConstants.Name);

        if (menu.CanAdd)
        {
            var items = await bridge.GetRecordAsync<Dtos.Scouting.BridgeMenuDto>(
                OnShortlistMenu(staffId).Props([ScoutingConstants.MenuItems]), cancellationToken);
            menu.Durations = (items.Values.Items.FirstOrDefault()?.ChildList ?? [])
                .Select(entry => entry.RowData?.Text ?? entry.Text ?? string.Empty)
                .ToList();
        }

        return menu;
    }

    public Task ShortlistAsync(int staffId, int duration, CancellationToken cancellationToken = default)
    {
        var payload = $"@{ScoutingConstants.MenuItems}[0].ChildList.{duration.ToString(CultureInfo.InvariantCulture)}.RowData.ActionData";

        return bridge.WriteAsync<JsonElement>(
            OnShortlistMenu(staffId).ToWrite("/native",
                ("event", ScoutingConstants.DoActionEvent), ("field", $"Data:{payload}"), ("template", "none")),
            cancellationToken);
    }

    // A staff member among the staff search's results, as the "Records" his menus apply to.
    private static BridgeQuery OnStaff(BridgeQuery query, int staffId)
    {
        return ScoutingBridgeClient.InSearch(query, StaffConstants.StaffSearch)
            .RefList(ScoutingConstants.Records, GameConstants.HumanRoot,
                $"{StaffConstants.Results}[{GameConstants.UniqueId}={staffId.ToString(CultureInfo.InvariantCulture)}]")
            .WithHumanAndTeam();
    }

    private static BridgeQuery OnShortlistMenu(int staffId)
    {
        return OnStaff(BridgeQuery.FromGame().Base(ScoutingConstants.Action).Context(ScoutingConstants.ActionId, StaffConstants.AddToShortlistAction), staffId);
    }

    private static string ActionKey(uint actionId)
    {
        return $"#{actionId.ToString(CultureInfo.InvariantCulture)}";
    }

    private static BridgeQuery InSearch()
    {
        return ScoutingBridgeClient.InSearch(BridgeQuery.FromHuman(), StaffConstants.StaffSearch).WithHumanAndTeam();
    }

    private static string Unsigned(uint value)
    {
        return $"u:{value.ToString(CultureInfo.InvariantCulture)}";
    }
}
