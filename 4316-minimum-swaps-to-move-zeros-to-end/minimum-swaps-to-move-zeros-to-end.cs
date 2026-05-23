public class Solution
{
    public int MinimumSwaps(int[] nums)
    {
        var count = nums.AsSpan().Count(0);
        return nums.AsSpan(..^count).Count(0);
    }
}