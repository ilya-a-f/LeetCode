public class Solution
{
    public int[] RearrangeArray(int[] nums)
    {
        var pos = 0;
        var neg = 0;
        var res = new int[nums.Length];

        foreach (var num in nums)
        {
            if (int.IsPositive(num))
                res[pos++ << 1 | 0] = num;
            else
                res[neg++ << 1 | 1] = num;
        }

        return res;
    }
}