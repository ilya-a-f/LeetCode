public class Solution
{
    public long MaximumTripletValue(int[] nums)
    {
        var result = 0L;
        var maxLeft = new int[nums.Length]; 
        var maxRight = new int[nums.Length];

        maxLeft[0] = nums[0];
        maxRight[^1] = nums[^1];

        for (var i = 1; i < nums.Length - 1; i++)
        {
            var j = nums.Length - i - 1;
            maxLeft[i] = Math.Max(maxLeft[i - 1], nums[i]);
            maxRight[j] = Math.Max(maxRight[j + 1], nums[j]);
        }

        for (var i = 1; i < nums.Length - 1; i++)
        {
            var value = 1L * (maxLeft[i - 1] - nums[i]) * maxRight[i + 1];
            result = Math.Max(result, value);
        }

        return result;
    }
}