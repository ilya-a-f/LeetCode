public class Solution
{
    public int DietPlanPerformance(int[] calories, int k, int lower, int upper)
    {
        var points = 0;
        var consumed = 0;

        for (var i = 0; i < calories.Length; i++)
        {
            consumed += calories[i];
            consumed -= calories.ElementAtOrDefault(i - k);
            points -= i >= k - 1 && consumed < lower ? 1 : 0;
            points += i >= k - 1 && consumed > upper ? 1 : 0;
        }

        return points;
    }
}