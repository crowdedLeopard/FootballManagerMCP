namespace FootballManager.Api.Requests.Training;

public class SetTrainingPositionRequest
{
    public string? Position { get; set; }
    public string? Role { get; set; }
    public string? OutOfPossessionRole { get; set; }
}
