public class Solution
{
    public long MaximumTripletValue(int[] nums)
    {
        var maxLeft = new int[nums.Length]; 
        var maxDiff = new int[nums.Length];
        var maxRight = new int[nums.Length];

        maxLeft[0] = nums[0];
        maxRight[^1] = nums[^1];

        for (var i = 1; i < nums.Length - 1; i++)
        {
            var j = nums.Length - i - 1;
            maxLeft[i] = Math.Max(maxLeft[i - 1], nums[i]);
            maxRight[j] = Math.Max(maxRight[j + 1], nums[j]);
        }

        var result = 0L;

        for (var i = 1; i < nums.Length - 1; i++)
        {
            result = Math.Max(result, 1L * (maxLeft[i - 1] - nums[i]) * maxRight[i + 1]);
        }

        return result;
    }
}