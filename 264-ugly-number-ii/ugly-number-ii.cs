public class Solution
{
    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            var min = set.Min;
            set.Remove(min);

            set.Add(min * 2);
            set.Add(min * 3);
            set.Add(min * 5);
        }

        return (int)set.Min;
    }
}