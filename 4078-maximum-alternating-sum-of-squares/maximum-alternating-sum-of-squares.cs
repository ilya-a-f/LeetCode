public class Solution
{
    static Comparison<int> Comparison =
        (a, b) => Math.Abs(a) - Math.Abs(b);

    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        var middle = nums.Length / 2;
        nums = nums.OrderBy(Math.Abs).ToArray();

        for (var i = 0; i < nums.Length; i++)
        {
            var sign = i < middle ? -1L : +1L;
            result += sign * nums[i] * nums[i];
        }

        return result;
    }
}