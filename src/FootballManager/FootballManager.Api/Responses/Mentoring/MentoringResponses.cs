namespace FootballManager.Api.Responses.Mentoring;

public class MentoringGroupsResponse
{
    public int? MaxGroupSize { get; set; }
    public List<MentoringGroupResponse> Groups { get; set; } = [];
}

public class MentoringGroupResponse
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<MentoringMemberResponse> Members { get; set; } = [];
}

public class MentoringMemberResponse
{
    public int? PlayerId { get; set; }
    public required string Name { get; set; }
    public int? Age { get; set; }
    public string? Influence { get; set; }
    public int? MentoringEffect { get; set; }
    public string? SocialGroup { get; set; }
    public string? Personality { get; set; }
    public int? Leadership { get; set; }
}
