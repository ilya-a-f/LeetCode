public class Solution
{
    public int DietPlanPerformance(int[] calories, int k, int lower, int upper)
    {
        var result = 0;
        var total = 0;

        for (var i = 0; i < calories.Length; i++)
        {
            total += calories[i];

            if (i - k >= 0)
                total -= calories[i - k];
            
            if (i - k + 1 >= 0)
            {
                result -= total < lower ? 1 : 0;
                result += total > upper ? 1 : 0;
            }
        }
        
        return result;
    }
}