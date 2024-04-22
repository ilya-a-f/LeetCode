public class Solution
{
    public int MinOperations(int[] nums)
    {
        var result = 0;
        var prev = nums[0];

        for (var i = 1; i < nums.Length; i++)
        {
            var curr = Math.Max(prev + 1, nums[i]);
            result += curr - nums[i];
            prev = curr;
        }

        return result;
    }
}