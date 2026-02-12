public class Solution
{
    const int MaxN = 1000;
    static int[] monobits;

    static Solution()
    {
        var list = new List<int>([0]);

        for (var mask = 1; mask < MaxN;)
        {
            list.Add(mask);
            mask <<= 1;
            mask |= 1;
        }

        monobits = list.ToArray();
    }

    public int CountMonobit(int n) =>
        Math.Abs(Array.BinarySearch(monobits, n) + 1);
}