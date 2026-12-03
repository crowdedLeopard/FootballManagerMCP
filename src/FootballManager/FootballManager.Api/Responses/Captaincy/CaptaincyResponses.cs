namespace FootballManager.Api.Responses.Captaincy;

public class CaptaincyResponse
{
    public CaptaincyPlayerResponse? Captain { get; set; }
    public CaptaincyPlayerResponse? ViceCaptain { get; set; }
}

public class CaptaincyPlayerResponse
{
    public int? PlayerId { get; set; }
    public required string Name { get; set; }
}

public class CaptaincyChangeResponse
{
    public bool Applied { get; set; }
    public required string Role { get; set; }
    public CaptaincyPlayerResponse? From { get; set; }
    public CaptaincyPlayerResponse? To { get; set; }
    public string? Warning { get; set; }
    public bool? Done { get; set; }
    public List<string> Notes { get; set; } = [];
}
