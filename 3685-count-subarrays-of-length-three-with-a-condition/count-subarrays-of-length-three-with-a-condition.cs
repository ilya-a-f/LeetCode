public class Solution
{
    public int CountSubarrays(int[] nums)
    {
        var result = 0;

        for (var i = 1; i < nums.Length - 1; i++)
        {
            var left = 2 * nums[i - 1];
            var right = 2 * nums[i + 1];

            if (left + right == nums[i])
                result += 1;
        }

        return result;
    }
}