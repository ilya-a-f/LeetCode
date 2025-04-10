public class Solution
{
    public int CountSubarrays(int[] nums)
    {
        var result = 0;

        for (var i = 1; i < nums.Length - 1; i++)
            if (nums[i] == 2 * (nums[i - 1] + nums[i + 1]))
                result += 1;

        return result;
    }
}