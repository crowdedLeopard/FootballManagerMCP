namespace FootballManager.Domain.Staff;

/// <summary>The user's club staff: who they are, what the board allows and the vacancies it has.</summary>
public class ClubStaff
{
    public int? Total { get; set; }

    /// <summary>The game's line on open positions, e.g. "1 available positions".</summary>
    public string? VacanciesSummary { get; set; }

    /// <summary>Coaching, Medical and Recruitment: how many the club has and the board's limit.</summary>
    public List<StaffDepartment> Departments { get; set; } = [];

    public List<StaffMember> Members { get; set; } = [];
}

public class StaffDepartment
{
    public string Name { get; set; } = string.Empty;
    public int? Count { get; set; }
    public int? MaxAllowed { get; set; }

    /// <summary>The roles the club has open in this department, as the staff screen lists them.</summary>
    public List<StaffVacancy> Vacancies { get; set; } = [];
}

public class StaffVacancy
{
    public string Role { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>A staff member, at the user's club or found by a staff search.</summary>
public class StaffMember
{
    public int? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? Age { get; set; }

    /// <summary>His job now, e.g. "Goalkeeping Coach"; empty for someone without a club.</summary>
    public string? Job { get; set; }

    public string? Club { get; set; }
    public string? Nation { get; set; }

    /// <summary>How the game rates him in each role it would consider him for (1-20, its stars), best first.</summary>
    public List<StaffRoleRating> Roles { get; set; } = [];

    /// <summary>His staff attributes (1-20) by the game's English name; unknown ones are left out.</summary>
    public Dictionary<string, int> Attributes { get; set; } = [];
}

public class StaffRoleRating
{
    public string Role { get; set; } = string.Empty;
    public int Rating { get; set; }
}

/// <summary>The roles the game's staff search filters on.</summary>
public enum StaffRole
{
    Manager,
    AssistantManager,
    HeadOfYouthDevelopment,
    Coach,
    GoalkeepingCoach,
    SetPieceCoach,
    FitnessCoach,
    HeadPerformanceAnalyst,
    PerformanceAnalyst,
    DirectorOfFootball,
    TechnicalDirector,
    Scout,
    RecruitmentAnalyst,
    LoanManager,
    Physio,
    SportsScientist
}

public class StaffSearchCriteria
{
    public StaffRole Role { get; set; }

    /// <summary>Only staff without a club (free to join).</summary>
    public bool UnemployedOnly { get; set; }

    public int? MaxAge { get; set; }

    /// <summary>The lowest rating (1-20) in the role searched for.</summary>
    public int? MinRoleRating { get; set; }

    /// <summary>Lowest values of staff attributes, by the names get_staff gives them.</summary>
    public Dictionary<string, int> MinAttributes { get; set; } = [];

    /// <summary>At most this many staff in the answer, best in the role first.</summary>
    public int Limit { get; set; } = 20;
}

public class StaffSearchResult
{
    public bool Applied { get; set; }
    public StaffSearchCriteria Planned { get; set; } = new();

    /// <summary>How many the game's search found, and how many of them were read and checked.</summary>
    public int? Found { get; set; }
    public int? Checked { get; set; }

    /// <summary>How many of those checked passed the age, rating and attribute minimums.</summary>
    public int? Matching { get; set; }

    public List<StaffMember> Staff { get; set; } = [];
    public List<string> Notes { get; set; } = [];
}
