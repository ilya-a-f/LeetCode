public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var max = 0;
        var cur = 0;
        var n = 0;

        foreach (var num in nums)
            n += num;

        for (var i = 0; i < nums.Length * 2; i++)
        {
            cur += NumAt(i);

            if (i - n >= 0)
                cur -= NumAt(i - n);

            max = Math.Max(max, cur);
        }

        return n - max;

        int NumAt(int i) => nums[(i + nums.Length) % nums.Length];
    }
}