public class Solution
{
    public int MinimumSwaps(int[] nums)
    {
        var total = nums.AsSpan(      ..).Count(0);
        var atEnd = nums.AsSpan(^total..).Count(0);
        return total - atEnd;
    }
}