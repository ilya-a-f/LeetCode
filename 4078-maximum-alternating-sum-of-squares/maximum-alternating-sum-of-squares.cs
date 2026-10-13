public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        var mid = (nums.Length + 1) / 2;
        Array.Sort(nums, (a, b) => Math.Abs(b) - Math.Abs(a));

        for (var i = 0; i < nums.Length; i++)
        {
            var sign = i < mid ? +1 : -1;
            result += 1L * sign * nums[i] * nums[i];
        }

        return result;
    }
}