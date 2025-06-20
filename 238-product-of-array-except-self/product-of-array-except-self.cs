public class Solution
{
    public int[] ProductExceptSelf(int[] nums)
    {
        var prefix = 1;
        var suffix = 1;
        var n = nums.Length;
        var result = new int[n];
        Array.Fill(result, 1);

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;
            result[i] *= prefix;
            result[j] *= suffix;
            prefix *= nums[i];
            suffix *= nums[j];
        }

        return result;
    }
}