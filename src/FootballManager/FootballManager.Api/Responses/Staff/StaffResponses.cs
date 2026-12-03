namespace FootballManager.Api.Responses.Staff;

public class StaffShortlistResponse
{
    public bool Applied { get; set; }
    public required string Duration { get; set; }
    public List<StaffShortlistEntryResponse> Staff { get; set; } = [];
}

public class StaffShortlistEntryResponse
{
    public int StaffId { get; set; }
    public string? Name { get; set; }
    public required string Status { get; set; }
    public string? Note { get; set; }
}

public class ClubStaffResponse
{
    public int? Total { get; set; }
    public string? VacanciesSummary { get; set; }
    public List<StaffDepartmentResponse> Departments { get; set; } = [];
    public List<StaffMemberResponse> Members { get; set; } = [];
}

public class StaffDepartmentResponse
{
    public required string Name { get; set; }
    public int? Count { get; set; }
    public int? MaxAllowed { get; set; }
    public List<StaffVacancyResponse>? Vacancies { get; set; }
}

public class StaffVacancyResponse
{
    public required string Role { get; set; }
    public int Count { get; set; }
}

public class StaffMemberResponse
{
    public int? Id { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Job { get; set; }
    public string? Club { get; set; }
    public string? Nation { get; set; }
    public List<StaffRoleRatingResponse> Roles { get; set; } = [];
    public Dictionary<string, int> Attributes { get; set; } = [];
}

public class StaffRoleRatingResponse
{
    public required string Role { get; set; }
    public int Rating { get; set; }
}

public class StaffSearchResponse
{
    public bool Applied { get; set; }
    public required StaffSearchPlanResponse Planned { get; set; }
    public int? Found { get; set; }
    public int? Checked { get; set; }
    public int? Matching { get; set; }
    public List<StaffMemberResponse> Staff { get; set; } = [];
    public List<string>? Notes { get; set; }
}

public class StaffSearchPlanResponse
{
    public required string Role { get; set; }
    public bool UnemployedOnly { get; set; }
    public int? MaxAge { get; set; }
    public int? MinRoleRating { get; set; }
    public Dictionary<string, int>? MinAttributes { get; set; }
    public int Limit { get; set; }
}
