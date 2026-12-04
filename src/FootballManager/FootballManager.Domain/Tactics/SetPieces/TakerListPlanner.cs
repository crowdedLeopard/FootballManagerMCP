namespace FootballManager.Domain.Tactics.SetPieces;

/// <summary>
/// The steps that turn a taker list into another, made as the game's screens make them: remove who isn't wanted (from
/// the bottom up, so the places above stay put), add who is missing at the end, then move players up one place at a
/// time until the order is right.
/// </summary>
public static class TakerListPlanner
{
    public static List<TakerStep> Plan(IReadOnlyList<int> current, IReadOnlyList<int> wanted)
    {
        var steps = new List<TakerStep>();
        var list = current.ToList();

        for (var place = list.Count - 1; place >= 0; place--)
        {
            if (!wanted.Contains(list[place]))
            {
                steps.Add(new TakerStep(TakerAction.Remove, list[place], place, place));
                list.RemoveAt(place);
            }
        }

        foreach (var player in wanted.Where(player => !list.Contains(player)))
        {
            steps.Add(new TakerStep(TakerAction.Add, player, list.Count, list.Count));
            list.Add(player);
        }

        for (var target = 0; target < wanted.Count; target++)
        {
            for (var place = list.IndexOf(wanted[target]); place > target; place--)
            {
                steps.Add(new TakerStep(TakerAction.Move, wanted[target], place, place - 1));
                (list[place - 1], list[place]) = (list[place], list[place - 1]);
            }
        }

        return steps;
    }
}
