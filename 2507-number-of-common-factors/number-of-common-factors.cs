public class Solution
{
    public int CommonFactors(int a, int b) =>
        Enumerable.Range(1, Math.Min(a, b)).Count(i => a % i == 0 && b % i == 0);
}