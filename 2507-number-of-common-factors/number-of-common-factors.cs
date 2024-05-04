public class Solution
{
    public int CommonFactors(int a, int b)
    {
        var gcd = GCD(a, b);
        return Enumerable.Range(1, gcd).Count(i => gcd % i == 0);
    }

    public int GCD(int a, int b) => b % a == 0 ? a : GCD(b % a, a);
}