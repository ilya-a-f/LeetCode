public class Solution
{
    public double CalculateTax(int[][] brackets, int income)
    {
        var prev = 0;
        var result = 0d;

        foreach (var bracket in brackets)
        {
            var upper = bracket[0];
            var percent = bracket[1] / 100d;
            var amount = Math.Min(income, upper) - prev;
            result += Math.Max(amount, 0) * percent;
            prev = upper;
        }

        return result;
    }
}