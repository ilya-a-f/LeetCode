public class Solution
{
    static readonly int N = 1690;

    static List<int> cache = new(N);

    public int NthUglyNumber(int n) => cache[n - 1];

    static Solution()
    {
        var set = new SortedSet<long>([1]);

        for (var i = 1; i <= N; i++)
        {
            var min = set.Min;
            cache.Add((int)min);

            set.Add(min * 2);
            set.Add(min * 3);
            set.Add(min * 5);
            set.Remove(min);
        }
    }
}