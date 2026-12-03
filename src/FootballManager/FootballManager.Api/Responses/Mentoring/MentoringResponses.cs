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

public class MentoringGroupChangeResponse
{
    public bool Applied { get; set; }
    public int GroupId { get; set; }
    public required string GroupName { get; set; }
    public List<MentoringPlayerResponse> MembersFrom { get; set; } = [];
    public List<MentoringPlayerResponse> MembersTo { get; set; } = [];
    public List<MentoringPlayerResponse> Added { get; set; } = [];
    public List<MentoringPlayerResponse> Removed { get; set; } = [];
    public bool? Done { get; set; }
    public List<string> Notes { get; set; } = [];
}

public class MentoringPlayerResponse
{
    public int PlayerId { get; set; }
    public required string Name { get; set; }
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
