public class Solution
{
    static readonly int maxN = 1690;

    static Dictionary<int, int> cache = new();

    public int NthUglyNumber(int n) => cache[n];

    static Solution()
    {
        var set = new SortedSet<long>([1]);

        for (var i = 1; i <= maxN; i++)
        {
            var min = set.Min;
            cache[i] = (int)min;
            set.Add(min * 2);
            set.Add(min * 3);
            set.Add(min * 5);
            set.Remove(min);
        }
    }
}