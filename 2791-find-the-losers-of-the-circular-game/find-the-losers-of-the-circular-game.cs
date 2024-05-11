public class Solution
{
    public int[] CircularGameLosers(int n, int k)
    {
        var winners = new HashSet<int>();
        for (int step = 0, i = 0; winners.Add(i % n + 1); i += k * ++step);
        return Enumerable.Range(1, n).Except(winners).ToArray();
    }
}