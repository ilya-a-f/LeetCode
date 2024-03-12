public class Solution
{
    public int SubtractProductAndSum(int n)
    {
        var prod = Digits(n).Aggregate(1, (agg, n) => agg * n);
        var sum  = Digits(n).Aggregate(0, (agg, n) => agg + n);
        return prod - sum;
    }

    public IEnumerable<int> Digits(int n)
    {
        while (n > 0)
        {
            yield return n % 10;
            n /= 10;
        }
    }
}