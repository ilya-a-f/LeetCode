public class Solution
{
    public int[] RearrangeArray(int[] nums)
    {
        var pos = -2;
        var neg = -1;
        var len = nums.Length;
        var res = new int[len];

        foreach (var num in nums)
        {
            if (int.IsPositive(num))
                res[pos += 2] = num;

            if (int.IsNegative(num))
                res[neg += 2] = num;
        }

        return res;
    }
}