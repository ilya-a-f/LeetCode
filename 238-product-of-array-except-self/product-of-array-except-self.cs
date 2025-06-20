public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        var prefix = 1;
        var suffix = 1;
        var n = nums.Length;
        var result = new int[n];
        Array.Fill(result, 1);

        for (int i = 0, j = n - 1; i < n; i++, j--)
        {
            result[i] *= prefix;
            result[j] *= suffix;
            prefix *= nums[i];
            suffix *= nums[j];
        }

        return result;
    }
}