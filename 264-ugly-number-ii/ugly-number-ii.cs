public class Solution
{
    public int NthUglyNumber(int n) => cache[n - 1];

    static List<int> cache = new();

    static Solution()
    {
        var s = new SortedSet<long>([1]);

        for (var n = s.Min; n <= int.MaxValue; n = s.Min)
        {
            cache.Add((int)n);
            s.Add(n * 2);
            s.Add(n * 3);
            s.Add(n * 5);
            s.Remove(n);
        }
    }
}