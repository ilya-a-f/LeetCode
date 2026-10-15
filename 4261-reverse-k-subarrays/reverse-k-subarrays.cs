public class Solution
{
    public int[] ReverseSubarrays(int[] nums, int k)
    {
        var len = nums.Length / k;

        for (var i = 0; i < nums.Length; i += len)
            nums.AsSpan(i, len).Reverse();

        return nums;
    }
}