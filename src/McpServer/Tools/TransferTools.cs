using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class TransferTools
{
    [McpServerTool(Name = "set_transfer_status")]
    [Description("Set the transfer status and/or the loan status of players of the user's own club, through each " +
                 "player's own \"Transfer\" menu in the running game, as the user would one by one. transferStatus: " +
                 "Listed (\"Transfer listed\": other clubs are told he's for sale) or None (\"No status set\": taken off " +
                 "the transfer list). loanStatus: Available (\"Available for loan\"), None (\"No status set\") or " +
                 "Unavailable (\"Unavailable for loan\"). Give one or both; a status left out is kept as it is. Up to 50 " +
                 "players per call, by FM id from get_squad. Only the club's own players: a player here on loan from " +
                 "another club, or one at another club, is skipped. Players already as asked are skipped (\"already as " +
                 "asked\"), as is a change the game greys out: it won't take a player off the transfer list while he's " +
                 "listed at his own request (a promise to sell him). get_squad's statuses show TransferListed and " +
                 "ListedForLoan for the result. By default a dry run that lists each player's statuses now and after, " +
                 "and the menu entries it would pick, in the game's language. Show the user who changes and ask. To " +
                 "apply, call again with apply=true and expectedPlayers set to the dry run's count: if the plan has " +
                 "changed since, nothing is sent. Each player's statuses are read back after sending. Applying stops at " +
                 "the first player the game refuses and says so, keeping the ones already done. About a second per " +
                 "player. Refused while a match is being played. Offers that come in for listed players arrive in the " +
                 "inbox; accepting them stays with the user.")]
    public static async Task<string> SetTransferStatus(
        IHttpClientFactory httpFactory,
        [Description("The FM ids of players of the user's club (at most 50).")]
        List<int> playerIds,
        [Description("Listed or None. Leave out to keep each player's transfer status.")]
        string? transferStatus = null,
        [Description("Available, None or Unavailable. Leave out to keep each player's loan status.")]
        string? loanStatus = null,
        [Description("False (the default) only checks. True changes the statuses: only once the user has agreed.")]
        bool apply = false,
        [Description("Needed with apply=true: the number of players the dry run listed (its count), as the user agreed to it.")]
        int? expectedPlayers = null)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PostAsJsonAsync(
            $"/api/v1/transfers/status?apply={apply.ToString().ToLowerInvariant()}",
            new { playerIds, transferStatus, loanStatus, expectedPlayers });

        return await response.ReadContentOrError();
    }
}
