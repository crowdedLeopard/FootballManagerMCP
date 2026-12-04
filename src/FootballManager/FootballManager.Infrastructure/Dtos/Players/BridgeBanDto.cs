namespace FootballManager.Infrastructure.Dtos.Players;

/// <summary>A player's ban standing in one competition: the game's line on it ("8 bookings from ban (1 match)"), and
/// whether he's serving a ban there now.</summary>
internal sealed class BridgeBanDto
{
    public string? Name { get; set; }
    public bool? BanIsActive { get; set; }
    public string? BanScopeString { get; set; }
    public string? BanDurationString { get; set; }
    public string? Reason { get; set; }
}
