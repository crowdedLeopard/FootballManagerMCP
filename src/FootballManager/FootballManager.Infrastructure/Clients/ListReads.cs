using FootballManager.Application.Exceptions;

namespace FootballManager.Infrastructure.Clients;

// Reads of several of the game's lists at once, where one list the game can't serve shouldn't sink the rest.
internal static class ListReads
{
    /// <summary>
    /// Waits for every read and returns each result in the reads' order, null for a read the game couldn't answer
    /// (a recruitment focus's list the game no longer holds by that id, say). Only when every read fails is that
    /// failure thrown: the game itself is then out of reach. Other exceptions, a cancellation among them, pass through.
    /// </summary>
    public static async Task<List<T?>> SkippingUnansweredAsync<T>(IReadOnlyList<Task<T>> reads) where T : class
    {
        try
        {
            await Task.WhenAll(reads);
        }
        catch (Exception) when (reads.All(read => read.IsCompletedSuccessfully || OnlyUnanswered(read)))
        {
            if (!reads.Any(read => read.IsCompletedSuccessfully))
            {
                throw;
            }
        }

        return reads.Select(read => read.IsCompletedSuccessfully ? read.Result : null).ToList();
    }

    private static bool OnlyUnanswered(Task read)
    {
        return read.Exception is { } failure && failure.InnerExceptions.All(exception => exception is GameUnavailableException);
    }
}
