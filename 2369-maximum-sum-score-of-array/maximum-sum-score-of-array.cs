public class Solution
{
    public long MaximumSumScore(int[] nums)
    {
        var maxScore = long.MinValue;
        var (first, last) = (0L, 0L);

        for (var i = 0; i < nums.Length; i++)
        {
            first += nums[i];
            last += nums[nums.Length - i - 1];
            var score = Math.Max(first, last);
            maxScore = Math.Max(score, maxScore);
        }

        return maxScore;
    }
}