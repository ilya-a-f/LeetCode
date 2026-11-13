public class Solution
{
    public IList<IList<int>> FindWinners(int[][] matches)
    {
        // player -> count of loses
        var players = new Dictionary<int, int>();
        var lost0 = new HashSet<int>();
        var lost1 = new HashSet<int>();

        foreach (var match in matches)
        {
            var winner = match[0];
            var loser  = match[1];

            if (players.TryAdd(winner, 0))
                lost0.Add(winner);

            if (players.TryGetValue(loser, out var loseCount) && loseCount == 0)
                lost0.Remove(loser);

            players[loser] = loseCount += 1;

            if (loseCount == 1)
                lost1.Add(loser);

            if (loseCount == 2)
                lost1.Remove(loser);
        }

        return [[..lost0.Order()], [..lost1.Order()]];
    }
}