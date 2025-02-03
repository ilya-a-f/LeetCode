public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = nums.Sum(Convert.ToInt64);
        return nums.SkipLast(1).Count(num =>
            (sumL += num) >= (sumR -= num));
    }
}