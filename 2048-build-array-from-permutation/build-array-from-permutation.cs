public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        var span = nums.AsSpan();

        foreach (ref var num in span)
        {
            var j = num % nums.Length;
            var val = nums[j] % nums.Length;
            num += val * nums.Length;
        }

        foreach (ref var num in span)
        {
            num /= nums.Length;
        }

        return nums;
    }
}