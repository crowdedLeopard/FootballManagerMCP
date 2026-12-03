namespace FootballManager.Api.Requests.Captaincy;

public class SetCaptainRequest
{
    public int PlayerId { get; set; }

    /// <summary>True to make him vice-captain rather than captain.</summary>
    public bool Vice { get; set; }
}
