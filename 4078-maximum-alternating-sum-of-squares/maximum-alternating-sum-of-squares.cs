public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
            nums[i] *= nums[i];

        var result = 0L;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
            result += i < nums.Length / 2 ? -nums[i] : nums[i];

        return result;
    }
}