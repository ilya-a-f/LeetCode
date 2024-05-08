public class Solution
{
    public int MaxDivScore(int[] nums, int[] divisors)
    {
        var result = int.MaxValue;
        var maxScore = int.MinValue;

        foreach (var div in divisors.Distinct())
        {
            var score = nums.Count(num => num % div == 0);

            if (score > maxScore || score == maxScore && div < result)
            {
                result = div;
                maxScore = score;
            }
        }

        return result;
    }
}