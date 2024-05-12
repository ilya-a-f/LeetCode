public class Solution
{
    public int MaximumStrongPairXor(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        for (var j = i; j < nums.Length; j++)
        {
            if (Math.Abs(nums[i] - nums[j]) <= Math.Min(nums[i], nums[j]))
                result = Math.Max(result, nums[i] ^ nums[j]);
        }

        return result;
    }
}