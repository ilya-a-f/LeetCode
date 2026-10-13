public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
            nums[i] *= nums[i];

        var result = 0L;
        var mid = nums.Length / 2;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
            result += i < mid ? -nums[i] : nums[i];

        return result;
    }
}