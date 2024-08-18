public class Solution
{
    static readonly int N = 1690;

    static List<long> cache = new(N);

    public int NthUglyNumber(int n) => (int)cache[n - 1];

    static Solution()
    {
        var set = new SortedSet<long>([1]);

        for (var i = 0; i < N; i++)
        {
            var min = set.Min;
            cache.Add(min);

            set.Add(min * 2);
            set.Add(min * 3);
            set.Add(min * 5);
            set.Remove(min);
        }
    }
}