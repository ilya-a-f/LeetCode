public class Solution
{
    public long MaximumSumScore(int[] nums)
    {
        var sum = 0L;

        foreach (var num in nums)
            sum += num;

        var maxScore = long.MinValue;
        var (first, last) = (0L, sum);

        foreach (var num in nums)
        {
            first += num;
            var score = Math.Max(first, last);
            maxScore = Math.Max(score, maxScore);
            last -= num;
        }

        return maxScore;
    }
}