using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public IList<IList<int>> FindWinners(int[][] matches)
    {
        var lost0 = new HashSet<int>();
        var lost1 = new HashSet<int>();
        var lostDict = new Dictionary<int, int>();

        foreach (var match in matches)
        {
            var winner = match[0];
            var loser  = match[1];

            if (lostDict.TryAdd(winner, 0))
                lost0.Add(winner);

            ref var lostCount = ref GetValueRefOrAddDefault(
                lostDict, loser, out var exists);

            if (exists && lostCount == 0)
                lost0.Remove(loser);

            if (++lostCount == 1)
                lost1.Add(loser);
            else if (lostCount == 2)
                lost1.Remove(loser);
        }

        return [[..lost0.Order()], [..lost1.Order()]];
    }
}