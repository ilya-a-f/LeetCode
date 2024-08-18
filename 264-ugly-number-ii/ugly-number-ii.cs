public class Solution
{
    List<int> factors = [2, 3, 5];

    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            set.UnionWith(factors.Select(f => f * set.Min));
            set.Remove(set.Min);
        }

        return (int)set.Min;
    }
}