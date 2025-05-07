public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        var len = nums.Length;
        var span = nums.AsSpan();

        foreach (ref var num in span)
            num += nums[num] % len * len;

        foreach (ref var num in span)
            num /= len;

        return nums;
    }
}