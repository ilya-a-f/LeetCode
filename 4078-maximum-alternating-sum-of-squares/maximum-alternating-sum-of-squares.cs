public class Solution
{
    static Comparison<int> Comparison =
        (a, b) => Math.Abs(b) - Math.Abs(a);

    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        Array.Sort(nums, Comparison);
        var middle = (nums.Length + 1) / 2;

        for (var i = 0; i < nums.Length; i++)
        {
            var sign = i < middle ? +1L : -1L;
            result += sign * nums[i] * nums[i];
        }

        return result;
    }
}