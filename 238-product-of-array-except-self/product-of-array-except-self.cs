public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        var result = new int[nums.Length];

        for (int prefix = 1, i = 0; i < nums.Length; i++)
        {
            result[i] = prefix;
            prefix *= nums[i];
        }

        for (int suffix = 1, j = 1; j <= nums.Length; j++)
        {
            result[^j] *= suffix;
            suffix *= nums[^j];
        }

        return result;
    }
}