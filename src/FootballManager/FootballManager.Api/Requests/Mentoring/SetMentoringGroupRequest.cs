namespace FootballManager.Api.Requests.Mentoring;

public class SetMentoringGroupRequest
{
    /// <summary>Player ids to put in the group.</summary>
    public List<int> Add { get; set; } = [];

    /// <summary>Player ids to take out of the group.</summary>
    public List<int> Remove { get; set; } = [];
}
