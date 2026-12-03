using FootballManager.Domain.Staff;

namespace FootballManager.Api.Requests.Staff;

public class SearchStaffRequest
{
    public StaffRole Role { get; set; }
    public bool UnemployedOnly { get; set; }
    public int? MaxAge { get; set; }
    public int? MinRoleRating { get; set; }
    public Dictionary<string, int>? MinAttributes { get; set; }
    public int? Limit { get; set; }
}
