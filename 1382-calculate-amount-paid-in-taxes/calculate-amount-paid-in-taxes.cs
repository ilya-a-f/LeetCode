public class Solution
{
    public double CalculateTax(int[][] brackets, int income)
    {
        var result = 0d;
        var lower = 0;

        foreach (var bracket in brackets)
        {
            if (income <= 0)
                break;

            var upper = bracket[0];
            var percent = bracket[1] / 100d;
            var amount = Math.Min(income, upper - lower);
            result += amount * percent;
            income -= amount;
            lower = upper;
        }

        return result;
    }
}