public class Solution
{
    public int MaxDivScore(int[] nums, int[] divisors)
    {
        var result = int.MaxValue;
        var maxScore = int.MinValue;

        foreach (var div in divisors.Distinct())
        {
            var score = 0;

            foreach (var num in nums)
                score += num % div == 0 ? 1 : 0;

            if (score > maxScore || score == maxScore && div < result)
            {
                result = div;
                maxScore = score;
            }
        }

        return result;
    }
}