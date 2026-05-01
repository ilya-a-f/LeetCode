public class Solution
{
    public int MaxRotateFunction(int[] nums)
    {
        var n = nums.Length;
        var (f, sum) = (0, 0);
        var result = int.MinValue;

        for (var i = 0; i < n; i++)
        {
            f += i * nums[i];
            sum += nums[i];
        }

        for (var i = 1; i <= n; i++)
        {
            f += sum - nums[^i] * n;
            result = Math.Max(result, f);
        }

        return result;
    }
}