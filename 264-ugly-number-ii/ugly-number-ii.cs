public class Solution
{
    List<int> factors = [2, 3, 5];

    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            var min = set.Min;
            set.Add(min * 2);
            set.Add(min * 3);
            set.Add(min * 5);
            set.Remove(min);
        }

        return (int)set.Min;
    }
}