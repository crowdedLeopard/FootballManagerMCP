using FootballManager.Domain.Staff;

namespace FootballManager.Infrastructure.Constants;

// The user's club staff, on the user's manager with the user's manager and team as contexts, and the game's staff
// search: the same search record as the player search (HumanPersonSearch), with its type set to the staff search.
internal static class StaffConstants
{
    public const string Total = "Team.StaffAllCount";
    public const string VacanciesSummary = "Team.StaffVacanciesString";
    public const string CoachingCount = "Team.StaffCoachingCount";
    public const string CoachingMax = "Team.StaffCoachingCountMaxAllowed";
    public const string MedicalCount = "Team.StaffMedicalCount";
    public const string MedicalMax = "Team.StaffMedicalCountMaxAllowed";
    public const string RecruitmentCount = "Team.StaffRecruitmentCount";
    public const string RecruitmentMax = "Team.StaffRecruitmentCountMaxAllowed";

    // Each {StaffVacancies: [{Count, DisplayString}], Count, DisplayString}.
    public const string CoachingVacancies = "Team.Club.CoachingVacancies";
    public const string MedicalVacancies = "Team.Club.MedicalVacancies";
    public const string RecruitmentVacancies = "Team.Club.ScoutingVacancies";

    public static readonly string[] Overview =
    [
        Total, VacanciesSummary, CoachingCount, CoachingMax, MedicalCount, MedicalMax, RecruitmentCount, RecruitmentMax,
        CoachingVacancies, MedicalVacancies, RecruitmentVacancies
    ];

    public const string Members = "Team.StaffAllList";

    // On a staff member. StaffRoles groups the roles the game rates him for (CoachingStaffRoles, ScoutingStaffRoles,
    // MedicalStaffRoles, ManagerialStaffRoles), each {JobType, JobString, PropertyValue: rating 1-20}.
    public const string Name = GameConstants.Name;
    public const string Age = "Age";
    public const string Job = "JobString";
    public const string Club = "ContractClub.Name";
    public const string Nation = "Nation.Name";
    public const string Roles = "StaffRoles";

    // The game's property for each staff attribute, by the name the tools give it.
    public static readonly IReadOnlyDictionary<string, string> Attributes = new Dictionary<string, string>
    {
        [StaffAttributes.Attacking] = "Attacking",
        [StaffAttributes.Defending] = "Defending",
        [StaffAttributes.Fitness] = "CoachingFitness",
        [StaffAttributes.Goalkeeping] = "GoalkeepingCoaching",
        [StaffAttributes.Tactical] = "Tactical",
        [StaffAttributes.Technical] = "Technical",
        [StaffAttributes.WorkingWithYoungsters] = "WorkingWithYoungster",
        [StaffAttributes.Adaptability] = "Adaptability",
        [StaffAttributes.Determination] = "Determination",
        [StaffAttributes.ManManagement] = "PeopleManagement",
        [StaffAttributes.Motivating] = "Motivating",
        [StaffAttributes.JudgingPlayerAbility] = "JudgingPlayerAbility",
        [StaffAttributes.JudgingPlayerPotential] = "JudgingPlayerPotential",
        [StaffAttributes.JudgingStaffAbility] = "JudgingStaffAbility",
        [StaffAttributes.Negotiating] = "Negotiating",
        [StaffAttributes.TacticalKnowledge] = "TacticalKnowledge",
        [StaffAttributes.DataAnalysis] = "AnalysingData",
        [StaffAttributes.Physiotherapy] = "Physiotherapy",
        [StaffAttributes.SportsScience] = "SportsScience"
    };

    public static readonly string[] MemberProperties =
        [GameConstants.UniqueId, Name, Age, Job, Club, Nation, Roles, .. Attributes.Values];

    // The staff search: the search record with Type 2 (the player search is 1).
    public const int StaffSearch = 2;
    public const string Results = "HumanPersonSearch.PersonList";

    // A staff member's menus (FM.GamePlugin.ActionID PersonAddNonPlayersToShortlist, PersonRemoveNonPlayersFromShortlist):
    // adding offers how long to keep him on the staff shortlist; removing is offered once he's on it.
    public const uint AddToShortlistAction = 2016504392;
    public const uint RemoveFromShortlistAction = 1798789238;
    public const string Status = "HumanPersonSearch.PersonListCountString";
    public const string RoleRule = PlayerSearchConstants.Filter + ".FilterRuleStaffRole";
    public const string EmployedRule = PlayerSearchConstants.Filter + ".FilterRuleEmployed";

    // FilterRuleEmployed's values: 0 any, 1 not employed, 2 by a club, 3 by a nation.
    public const uint NotEmployed = 1;

    // FilterRuleStaffRole's value for each role: the game's job type.
    public static readonly IReadOnlyDictionary<StaffRole, uint> JobTypes = new Dictionary<StaffRole, uint>
    {
        [StaffRole.Manager] = 16,
        [StaffRole.AssistantManager] = 20,
        [StaffRole.HeadOfYouthDevelopment] = 64,
        [StaffRole.Coach] = 2,
        [StaffRole.GoalkeepingCoach] = 34,
        [StaffRole.SetPieceCoach] = 22,
        [StaffRole.FitnessCoach] = 26,
        [StaffRole.HeadPerformanceAnalyst] = 62,
        [StaffRole.PerformanceAnalyst] = 60,
        [StaffRole.DirectorOfFootball] = 10,
        [StaffRole.TechnicalDirector] = 88,
        [StaffRole.Scout] = 14,
        [StaffRole.RecruitmentAnalyst] = 58,
        [StaffRole.LoanManager] = 86,
        [StaffRole.Physio] = 12,
        [StaffRole.SportsScientist] = 48
    };
}
