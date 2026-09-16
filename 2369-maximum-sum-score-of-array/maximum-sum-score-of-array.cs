public class Solution
{
    public long MaximumSumScore(int[] nums)
    {
        var (first, last) = (0L, 0L);
        var maxScore = long.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            first += nums[i];
            maxScore = Math.Max(first, maxScore);

            last += nums[nums.Length - i - 1];
            maxScore = Math.Max(last, maxScore);
        }

        return maxScore;
    }
}