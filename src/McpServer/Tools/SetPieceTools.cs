using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class SetPieceTools
{
    private const string Kinds =
        "Corners, FreeKicksShootingRange, FreeKicksWide, FreeKicksDeep or ThrowIns (one list for the whole pitch: the " +
        "game's defensive, middle and attacking thirds share it)";

    [McpServerTool(Name = "get_set_pieces")]
    [Description("Get who takes the user's team's set pieces in the active tactic of their running Football Manager 27 " +
                 "save. Read-only. Returns every taker list, each a set piece (" + Kinds + ") from one side (Left or " +
                 "Right, which the game labels 'Left Footers' and 'Right Footers' for corners and free kicks), takers " +
                 "first choice first; and the penalty takers in order. Players carry their FM id (as get_squad lists " +
                 "them); one no longer in the squad has none. Use get_squad with includeAttributes for Corners, Free " +
                 "Kick Taking, Long Throws, Penalty Taking, Crossing and footedness. Fails with a 503 when the game " +
                 "isn't running or no save is loaded.")]
    public static async Task<string> GetSetPieces(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/set-pieces");
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "set_set_piece_takers")]
    [Description("Set who takes one set piece from one side (or both) in the active tactic of the user's running game, " +
                 "as the game's set-piece takers screen does. The list becomes exactly the players given, in that order " +
                 "(first choice first): players not given are removed, new ones added, the rest reordered. By default " +
                 "a dry run: it shows each list as it is (from), as it would be (to) and the steps, changing nothing. " +
                 "Only call again with apply=true once the user has agreed; the steps are then made one at a time with " +
                 "the list read back after each, and the answer has each list as the game shows it (after) and whether " +
                 "it matches (done). A step the game doesn't take stops that list and is named in notes. Refused while " +
                 "a match is being played.")]
    public static async Task<string> SetSetPieceTakers(
        IHttpClientFactory httpFactory,
        [Description("The set piece: " + Kinds + ".")]
        string kind,
        [Description("Left, Right, or Both to give both lists the same takers.")]
        string side,
        [Description("The takers' FM ids (as get_squad lists them), first choice first. Usually three; an empty list " +
                     "clears the list.")]
        int[] playerIds,
        [Description("False (the default) only plans. True makes the change: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/set-pieces/takers?apply={apply.ToString().ToLowerInvariant()}",
            new { kind, side, playerIds });
        return await response.ReadContentOrError();
    }

    [McpServerTool(Name = "set_penalty_takers")]
    [Description("Set the penalty takers of the active tactic in the user's running game, as the game's penalties screen " +
                 "does: the list becomes exactly the players given, in that order (first choice first). A dry run by " +
                 "default, showing the list as it is, as it would be and the steps; apply=true, only once the user has " +
                 "agreed, makes the steps one at a time and reads the list back (after, done). Refused while a match is " +
                 "being played.")]
    public static async Task<string> SetPenaltyTakers(
        IHttpClientFactory httpFactory,
        [Description("The penalty takers' FM ids (as get_squad lists them), first choice first.")]
        int[] playerIds,
        [Description("False (the default) only plans. True makes the change: only once the user has agreed.")]
        bool apply = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.PutAsJsonAsync(
            $"/api/v1/set-pieces/penalties?apply={apply.ToString().ToLowerInvariant()}",
            new { playerIds });
        return await response.ReadContentOrError();
    }
}
