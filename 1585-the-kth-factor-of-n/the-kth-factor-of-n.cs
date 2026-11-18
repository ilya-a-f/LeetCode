public class Solution
{
    public int KthFactor(int n, int k)
    {
        for (var i = 1; i * i < n; i++)
        {
            if (n % i != 0)
                continue;

            if (--k == 0)
                return i;
        }

        for (var i = (int)Math.Sqrt(n); i >= 1; i--)
        {
            if (n % i != 0)
                continue;

            if (--k == 0)
                return n / i;
        }

        return -1;
    }
}