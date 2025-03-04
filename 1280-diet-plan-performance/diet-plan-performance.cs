public class Solution
{
    public int DietPlanPerformance(int[] calories, int k, int lower, int upper)
    {
        var total = 0;
        var score = 0;

        for (var i = 0; i < calories.Length; i++)
        {
            total += calories.ElementAt(i);
            total -= calories.ElementAtOrDefault(i - k);
            score += (i >= k - 1 && total > upper) ? 1 : 0;
            score -= (i >= k - 1 && total < lower) ? 1 : 0;
        }

        return score;
    }
}