public class Solution
{
    public int[] ReverseSubarrays(int[] nums, int k)
    {
        var n = nums.Length / k;

        for (var i = 0; i < nums.Length; i += n)
            nums.AsSpan(i, n).Reverse();

        return nums;
    }
}