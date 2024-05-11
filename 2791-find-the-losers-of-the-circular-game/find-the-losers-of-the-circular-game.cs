public class Solution
{
    public int[] CircularGameLosers(int n, int k)
    {
        var winners = new HashSet<int>();

        Enumerable.Range(0, int.MaxValue)
            .Select(turn => k * (turn + 1) * turn / 2)
            .TakeWhile(i => winners.Add(i % n + 1))
            .Count();

        return Enumerable.Range(1, n).Except(winners).ToArray();
    }
}