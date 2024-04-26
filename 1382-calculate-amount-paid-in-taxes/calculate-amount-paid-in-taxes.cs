public class Solution
{
    public double CalculateTax(int[][] brackets, int income) => brackets
        .Prepend([0, 0])
        .Zip(brackets)
        .Sum(p => Math.Max(Math.Min(income, p.Second[0]) - p.First[0], 0) * p.Second[1] / 100d);
}