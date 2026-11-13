public class Solution
{
    public IList<IList<int>> FindWinners(int[][] matches)
    {
        var lost0 = new HashSet<int>();
        var lost1 = new HashSet<int>();
        var players = new Dictionary<int, int>();

        foreach (var match in matches)
        {
            var winner = match[0];
            var loser  = match[1];

            if (players.TryAdd(winner, 0))
                lost0.Add(winner);

            if (players.TryGetValue(loser, out var lostCount) && lostCount == 0)
                lost0.Remove(loser);

            players[loser] = lostCount += 1;

            if (lostCount == 1)
                lost1.Add(loser);

            if (lostCount == 2)
                lost1.Remove(loser);
        }

        return [[..lost0.Order()], [..lost1.Order()]];
    }
}