public class Solution
{
    public int[] CircularGameLosers(int n, int k)
    {
        var friends = Enumerable.Range(1, n).ToHashSet();

        Enumerable.Range(0, int.MaxValue)
            .Select(turn => k * (turn + 1) * turn / 2)
            .TakeWhile(i => friends.Remove(i % n + 1))
            .Count();

        return [..friends];
    }
}