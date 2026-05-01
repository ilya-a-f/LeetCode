public class Solution
{
    public int MaxRotateFunction(int[] nums)
    {
        var f = 0;
        var sum = 0;
        var n = nums.Length;
        var result = int.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
            f += i * nums[i];
        }

        for (var i = 1; i <= n; i++)
        {
            f += sum - nums[^i];
            f -= nums[^i] * (n - 1);
            result = Math.Max(result, f);
        }

        return result;
    }
}