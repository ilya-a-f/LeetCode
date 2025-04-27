public class Solution
{
    public int CountSubarrays(int[] nums)
    {
        var result = 0;

        for (var i = 1; i < nums.Length - 1; i++)
        {
            var first = 2 * nums[i - 1];
            var third = 2 * nums[i + 1];

            if (first + third == nums[i])
                result += 1;
        }

        return result;
    }
}