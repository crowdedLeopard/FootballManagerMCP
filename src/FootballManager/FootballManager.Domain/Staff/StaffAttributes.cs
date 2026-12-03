namespace FootballManager.Domain.Staff;

/// <summary>The staff attributes the tools give, by name.</summary>
public static class StaffAttributes
{
    public const string Attacking = "Attacking";
    public const string Defending = "Defending";
    public const string Fitness = "Fitness";
    public const string Goalkeeping = "Goalkeeping";
    public const string Tactical = "Tactical";
    public const string Technical = "Technical";
    public const string WorkingWithYoungsters = "WorkingWithYoungsters";
    public const string Adaptability = "Adaptability";
    public const string Determination = "Determination";
    public const string ManManagement = "ManManagement";
    public const string Motivating = "Motivating";
    public const string JudgingPlayerAbility = "JudgingPlayerAbility";
    public const string JudgingPlayerPotential = "JudgingPlayerPotential";
    public const string JudgingStaffAbility = "JudgingStaffAbility";
    public const string Negotiating = "Negotiating";
    public const string TacticalKnowledge = "TacticalKnowledge";
    public const string DataAnalysis = "DataAnalysis";
    public const string Physiotherapy = "Physiotherapy";
    public const string SportsScience = "SportsScience";

    public static readonly string[] All =
    [
        Attacking, Defending, Fitness, Goalkeeping, Tactical, Technical, WorkingWithYoungsters, Adaptability, Determination,
        ManManagement, Motivating, JudgingPlayerAbility, JudgingPlayerPotential, JudgingStaffAbility, Negotiating,
        TacticalKnowledge, DataAnalysis, Physiotherapy, SportsScience
    ];
}
