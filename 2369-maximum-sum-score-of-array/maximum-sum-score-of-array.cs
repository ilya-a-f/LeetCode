public class Solution
{
    public long MaximumSumScore(int[] nums)
    {
        var sum = 0L;

        foreach (var num in nums)
            sum += num;

        var maxScore = long.MinValue;
        var curSum = 0L;

        foreach (var num in nums)
        {
            curSum += num;
            var score = Math.Max(curSum, sum - curSum + num);
            maxScore = Math.Max(score, maxScore);
        }

        return maxScore;
    }
}