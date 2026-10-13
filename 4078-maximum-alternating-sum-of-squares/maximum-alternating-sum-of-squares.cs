public class Solution
{
    public long MaxAlternatingSum(int[] nums)
    {
        var result = 0L;
        var middle = nums.Length / 2;

        foreach (ref var num in nums.AsSpan())
            num *= num;

        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
            result += i < middle ? -nums[i] : nums[i];

        return result;
    }
}