public class Solution
{
    public double Average(int[] salary) =>
        (double)(salary.Sum() - salary.Min() - salary.Max()) / (salary.Length - 2);
}