public class Solution
{
    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            var min = set.Min;
            set.UnionWith([min * 2, min * 3, min * 5]);
            set.Remove(min);
        }

        return (int)set.Min;
    }
}