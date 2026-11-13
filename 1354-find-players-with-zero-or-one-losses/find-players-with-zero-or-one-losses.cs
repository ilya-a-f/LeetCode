using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public IList<IList<int>> FindWinners(int[][] matches)
    {
        var lost0 = new HashSet<int>();
        var lost1 = new HashSet<int>();
        var lost = new Dictionary<int, int>();

        foreach (var match in matches)
        {
            var winner = match[0];
            var loser  = match[1];

            if (!lost.ContainsKey(winner))
                lost0.Add(winner);
            
            lost.TryAdd(winner, 0);

            ref var count = ref GetValueRefOrAddDefault(
                lost, loser, out var exists);

            if (exists && count == 0)
                lost0.Remove(loser);

            count += 1;
            
            if (count == 1)
                lost1.Add(loser);
            else if (count == 2)
                lost1.Remove(loser);
        }

        return [[..lost0.Order()], [..lost1.Order()]];
    }
}