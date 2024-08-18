public class Solution
{
    List<int> factors = [2, 3, 5];

    public int NthUglyNumber(int n)
    {
        var set = new SortedSet<long>([1]);

        while (--n > 0)
        {
            set.Add(set.Min * 2);
            set.Add(set.Min * 3);
            set.Add(set.Min * 5);
            set.Remove(set.Min);
        }

        return (int)set.Min;
    }
}