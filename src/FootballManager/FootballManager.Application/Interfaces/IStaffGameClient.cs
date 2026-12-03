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
}
