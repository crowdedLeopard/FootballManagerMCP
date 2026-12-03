using FootballManager.Domain.Staff;

namespace FootballManager.Application.Interfaces;

/// <summary>
/// Reads the user's club staff and runs the game's staff search. Throws <see cref="Exceptions.GameUnavailableException"/>
/// when the game can't be reached.
/// </summary>
public interface IStaffGameClient
{
    Task<ClubStaff> GetStaffAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs the game's staff search for the role (and only staff without a club when asked), replacing the filter its
    /// staff search screen held, and reads up to <paramref name="scan"/> of the staff it finds. Returns them and the
    /// search's size.
    /// </summary>
    Task<(List<StaffMember> Staff, int? Found)> SearchAsync(StaffSearchCriteria criteria, int scan, CancellationToken cancellationToken = default);

    /// <summary>
    /// The staff shortlist menu the game offers for a staff member among the staff search's results, or null when he
    /// isn't among them.
    /// </summary>
    Task<StaffShortlistMenu?> GetShortlistMenuAsync(int staffId, CancellationToken cancellationToken = default);

    /// <summary>Adds him to the staff shortlist for the menu's <paramref name="duration"/>-th choice.</summary>
    Task ShortlistAsync(int staffId, int duration, CancellationToken cancellationToken = default);
}
