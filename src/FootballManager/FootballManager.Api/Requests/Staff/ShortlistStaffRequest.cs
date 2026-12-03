namespace FootballManager.Api.Requests.Staff;

public class ShortlistStaffRequest
{
    /// <summary>Staff ids, as search_staff lists them.</summary>
    public List<int> StaffIds { get; set; } = [];

    /// <summary>How long to keep them on the shortlist, as the game's menu words it ("Indefinitely", "1 Month", ...).</summary>
    public string? Duration { get; set; }
}
