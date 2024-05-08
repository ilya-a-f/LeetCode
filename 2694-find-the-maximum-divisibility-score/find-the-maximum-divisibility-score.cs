public class Solution
{
    public int MaxDivScore(int[] nums, int[] divisors)
    {
        var resultDiv = int.MaxValue;
        var resultScore = int.MinValue;

        foreach (var div in divisors)
        {
            var score = 0;

            foreach (var num in nums)
                score += num % div == 0 ? 1 : 0;

            if (score > resultScore || score == resultScore && div < resultDiv)
            {
                resultDiv = div;
                resultScore = score;
            }
        }

        return resultDiv;
    }
}