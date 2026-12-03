namespace FootballManager.Api.Responses.Training;

public class TrainingPositionChangeResponse
{
    public bool Applied { get; set; }
    public int PlayerId { get; set; }
    public required string Name { get; set; }
    public string? PositionFrom { get; set; }
    public string? RoleFrom { get; set; }
    public string? OutOfPossessionRoleFrom { get; set; }
    public string? PositionTo { get; set; }
    public string? RoleTo { get; set; }
    public string? OutOfPossessionRoleTo { get; set; }
    public bool? PositionAndRoleDone { get; set; }
    public bool? OutOfPossessionRoleDone { get; set; }
    public List<string>? Notes { get; set; }
}
