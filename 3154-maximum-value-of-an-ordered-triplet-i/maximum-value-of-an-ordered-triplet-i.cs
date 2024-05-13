public class Solution
{
    public long MaximumTripletValue(int[] nums)
    {
        var result = 0L;

        for (var i = 0;     i <= nums.Length - 3; i++)
        for (var j = i + 1; j <= nums.Length - 2; j++)
        for (var k = j + 1; k <= nums.Length - 1; k++)
        {
            result = Math.Max(result, 1L * (nums[i] - nums[j]) * nums[k]);
        }

        return result;
    }
}