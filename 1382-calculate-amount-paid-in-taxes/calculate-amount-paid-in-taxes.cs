public class Solution
{
    public double CalculateTax(int[][] brackets, int income) =>
        1.0 / 100 * brackets.Prepend([0, 0]).Zip(brackets).Sum(p =>
            Math.Max(0, Math.Min(income, p.Item2[0]) - p.Item1[0]) * p.Item2[1]);
}