public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        var middle = (nums.Length + 1) / 2;
        nums = [..nums.OrderByDescending(Math.Abs)];

        for (var i = 0; i < nums.Length; i++)
        {
            var sign = i < middle ? +1L : -1L;
            result += sign * nums[i] * nums[i];
        }

        return result;
    }
}