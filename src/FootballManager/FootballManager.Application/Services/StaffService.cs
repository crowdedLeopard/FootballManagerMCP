using FluentResults;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Domain.Staff;

namespace FootballManager.Application.Services;

public interface IStaffService
{
    Task<Result<ClubStaff>> GetStaffAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks a staff search; runs it in the game's staff search screen only when <paramref name="apply"/> is set, then
    /// returns the best staff it found for the role.
    /// </summary>
    Task<Result<StaffSearchResult>> SearchAsync(StaffSearchCriteria criteria, bool apply, CancellationToken cancellationToken = default);

    /// <summary>
    /// Puts staff from the staff search's results on the staff shortlist for <paramref name="duration"/> (as the game's
    /// menu words it, "Indefinitely" by default); a dry run unless <paramref name="apply"/>, each read back once sent.
    /// </summary>
    Task<Result<StaffShortlistResult>> ShortlistAsync(
        IReadOnlyList<int> staffIds, string? duration, bool apply, CancellationToken cancellationToken = default);
}

public class StaffService(IStaffGameClient gameClient) : IStaffService
{
    public const int MaxLimit = 50;

    // How many of the search's staff are read and checked: about a second per 40.
    public const int Scan = 400;

    public async Task<Result<ClubStaff>> GetStaffAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return Result.Ok(await gameClient.GetStaffAsync(cancellationToken));
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<ClubStaff>(new GameUnavailableError(exception.Message));
        }
    }

    public async Task<Result<StaffSearchResult>> SearchAsync(
        StaffSearchCriteria criteria, bool apply, CancellationToken cancellationToken = default)
    {
        // Attribute names as the tools give them, whatever their case.
        criteria.MinAttributes = criteria.MinAttributes
            .GroupBy(minimum => StaffAttributes.All.FirstOrDefault(name => name.Equals(minimum.Key, StringComparison.OrdinalIgnoreCase)) ?? minimum.Key)
            .ToDictionary(group => group.Key, group => group.Max(minimum => minimum.Value));

        var errors = Check(criteria);

        if (errors.Count > 0)
        {
            return Result.Fail<StaffSearchResult>(errors);
        }

        var result = new StaffSearchResult { Applied = apply, Planned = criteria };

        if (!apply)
        {
            result.Notes.Add("Dry run: nothing changed. Running it replaces the filter on the game's staff search screen.");
            return Result.Ok(result);
        }

        try
        {
            var (staff, found) = await gameClient.SearchAsync(criteria, Scan, cancellationToken);
            var role = Label(criteria.Role);
            var matching = staff
                .Where(member => criteria.MaxAge is not { } max || member.Age is not { } age || age <= max)
                .Where(member => criteria.MinRoleRating is not { } min || Rating(member, role) >= min)
                .Where(member => criteria.MinAttributes.All(minimum =>
                    member.Attributes.TryGetValue(minimum.Key, out var value) && value >= minimum.Value))
                .OrderByDescending(member => Rating(member, role))
                .ThenByDescending(member => member.Attributes.Values.Sum())
                .ToList();

            result.Found = found;
            result.Checked = staff.Count;
            result.Matching = matching.Count;
            result.Staff = matching.Take(criteria.Limit).ToList();

            if (found > staff.Count)
            {
                result.Notes.Add($"The game found {found}; only the first {staff.Count} in its order were checked. " +
                                 "Narrow the search (unemployedOnly) to check them all.");
            }

            return Result.Ok(result);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<StaffSearchResult>(new GameUnavailableError(exception.Message));
        }
        catch (GameRejectedException exception)
        {
            return Result.Fail<StaffSearchResult>(new ValidationError("game", [exception.Message]));
        }
    }

    public const int MaxShortlist = 10;
    public const string DefaultDuration = "Indefinitely";

    public async Task<Result<StaffShortlistResult>> ShortlistAsync(
        IReadOnlyList<int> staffIds, string? duration, bool apply, CancellationToken cancellationToken = default)
    {
        if (staffIds.Count is 0 or > MaxShortlist)
        {
            return Result.Fail<StaffShortlistResult>(new ValidationError("staffIds", [$"Give 1 to {MaxShortlist} staff ids."]));
        }

        var wanted = string.IsNullOrWhiteSpace(duration) ? DefaultDuration : duration.Trim();
        var result = new StaffShortlistResult { Applied = apply, Duration = wanted };

        try
        {
            var plan = new List<(StaffShortlistEntry Entry, int Duration)>();

            foreach (var id in staffIds.Distinct())
            {
                var menu = await gameClient.GetShortlistMenuAsync(id, cancellationToken);
                var entry = new StaffShortlistEntry { StaffId = id, Name = menu?.Name };
                result.Staff.Add(entry);

                if (menu is null)
                {
                    entry.Status = "not found";
                    entry.Note = "He isn't in the staff search's results: run search_staff for his role first.";
                    continue;
                }

                if (menu.IsShortlisted || !menu.CanAdd)
                {
                    entry.Status = menu.IsShortlisted ? "already shortlisted" : "not offered";
                    entry.Note = menu.IsShortlisted ? null : "The game doesn't offer to shortlist him.";
                    continue;
                }

                var index = menu.Durations.FindIndex(d => string.Equals(d, wanted, StringComparison.OrdinalIgnoreCase));

                if (index < 0)
                {
                    return Result.Fail<StaffShortlistResult>(new ValidationError("duration",
                        [$"'{wanted}' isn't a choice; the game offers {string.Join(", ", menu.Durations)}."]));
                }

                entry.Status = "planned";
                plan.Add((entry, index));
            }

            if (!apply)
            {
                return Result.Ok(result);
            }

            foreach (var (entry, index) in plan)
            {
                try
                {
                    await gameClient.ShortlistAsync(entry.StaffId, index, cancellationToken);
                    await Task.Delay(TimeSpan.FromMilliseconds(400), cancellationToken);
                    var after = await gameClient.GetShortlistMenuAsync(entry.StaffId, cancellationToken);
                    entry.Status = after?.IsShortlisted == true ? "added" : "not added";
                }
                catch (GameRejectedException exception)
                {
                    entry.Status = "not added";
                    entry.Note = $"The game didn't take it ({exception.Message}).";
                }
            }

            return Result.Ok(result);
        }
        catch (GameUnavailableException exception)
        {
            return Result.Fail<StaffShortlistResult>(new GameUnavailableError(exception.Message));
        }
    }

    // "DirectorOfFootball" as the game writes the role: "Director of Football".
    public static string Label(StaffRole role)
    {
        return role switch
        {
            StaffRole.AssistantManager => "Assistant Manager",
            StaffRole.HeadOfYouthDevelopment => "Head of Youth Development",
            StaffRole.GoalkeepingCoach => "Goalkeeping Coach",
            StaffRole.SetPieceCoach => "Set Piece Coach",
            StaffRole.FitnessCoach => "Fitness Coach",
            StaffRole.HeadPerformanceAnalyst => "Head Performance Analyst",
            StaffRole.PerformanceAnalyst => "Performance Analyst",
            StaffRole.DirectorOfFootball => "Director of Football",
            StaffRole.TechnicalDirector => "Technical Director",
            StaffRole.RecruitmentAnalyst => "Recruitment Analyst",
            StaffRole.LoanManager => "Loan Manager",
            StaffRole.SportsScientist => "Sports Scientist",
            _ => role.ToString()
        };
    }

    private static int Rating(StaffMember member, string role)
    {
        return member.Roles.Where(r => string.Equals(r.Role, role, StringComparison.OrdinalIgnoreCase)).Select(r => r.Rating).DefaultIfEmpty(0).Max();
    }

    private static List<IError> Check(StaffSearchCriteria criteria)
    {
        var errors = new List<IError>();

        if (!Enum.IsDefined(criteria.Role))
        {
            errors.Add(new ValidationError("role", [$"The role is one of {string.Join(", ", Enum.GetNames<StaffRole>())}."]));
        }

        if (criteria.Limit is < 1 or > MaxLimit)
        {
            errors.Add(new ValidationError("limit", [$"The limit runs 1 to {MaxLimit}."]));
        }

        if (criteria.MaxAge is < 16 or > 90)
        {
            errors.Add(new ValidationError("maxAge", ["The oldest age runs 16 to 90."]));
        }

        if (criteria.MinRoleRating is < 1 or > 20)
        {
            errors.Add(new ValidationError("minRoleRating", ["The role rating runs 1 to 20."]));
        }

        foreach (var (name, value) in criteria.MinAttributes)
        {
            if (!StaffAttributes.All.Contains(name))
            {
                errors.Add(new ValidationError("minAttributes", [$"'{name}' isn't a staff attribute: one of {string.Join(", ", StaffAttributes.All)}."]));
            }
            else if (value is < 1 or > 20)
            {
                errors.Add(new ValidationError("minAttributes", [$"{name} runs 1 to 20."]));
            }
        }

        return errors;
    }
}
