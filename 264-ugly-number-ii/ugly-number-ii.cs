public class Solution
{
    public int NthUglyNumber(int n) => cache[n - 1];

    static List<int> cache = new();

    static Solution()
    {
        var set = new SortedSet<long>([1]);

        for (var n = set.Min; n <= int.MaxValue; n = set.Min)
        {
            cache.Add((int)n);
            set.Add(n * 2);
            set.Add(n * 3);
            set.Add(n * 5);
            set.Remove(n);
        }
    }
}