public class Solution
{
    public double CalculateTax(int[][] brackets, int income)
    {
        var prev = 0;
        var result = 0d;

        foreach (var bracket in brackets)
        {
            var amount = Math.Min(income, bracket[0]) - prev;
            result += Math.Max(amount, 0) * bracket[1] / 100d;
            prev = bracket[0];
        }

        return result;
    }
}