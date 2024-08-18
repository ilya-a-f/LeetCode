public class Solution
{
    List<int> factors = [2, 3, 5];

    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            var min = set.Min;
            set.UnionWith(factors.Select(f => f * min));
            set.Remove(min);
        }

        return (int)set.Min;
    }
}