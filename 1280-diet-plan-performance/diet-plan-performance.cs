public class Solution
{
    public int DietPlanPerformance(int[] calories, int k, int lower, int upper)
    {
        var points = 0;
        var consumed = 0;

        for (var i = 0; i < calories.Length; i++)
        {
            consumed += calories[i];

            if (i - k >= 0)
                consumed -= calories[i - k];

            if (i >= k - 1)
            {
                points -= consumed < lower ? 1 : 0;
                points += consumed > upper ? 1 : 0;
            }
        }

        return points;
    }
}