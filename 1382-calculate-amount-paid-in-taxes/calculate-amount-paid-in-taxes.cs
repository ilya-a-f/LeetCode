public class Solution
{
    public double CalculateTax(int[][] brackets, int income)
    {
        var result = 0d;
        var prevUpper = 0;

        foreach (var bracket in brackets)
        {
            if (income <= 0)
                break;

            var min = Math.Min(income, bracket[0] - prevUpper);
            result += min * bracket[1] / 100d;
            income -= min;
            prevUpper = bracket[0];
        }

        return result;        
    }
}