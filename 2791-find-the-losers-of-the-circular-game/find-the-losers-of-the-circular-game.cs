public class Solution
{
    public int[] CircularGameLosers(int n, int k)
    {
        var winners = new HashSet<int>();
        for (int step = 0, i = 0; winners.Add(i % n); i += k * ++step);
            //Console.WriteLine($"step={step} i={i} winners={string.Join(", ", winners.Order())}");
        return Enumerable.Range(0, n).Except(winners).Select(i => i + 1).ToArray();
    }
}