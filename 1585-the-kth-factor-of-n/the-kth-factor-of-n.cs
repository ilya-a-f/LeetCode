public class Solution
{
    public int KthFactor(int n, int k)
    {
        var factors = new List<int>();

        for (var i = 1; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                if (--k == 0)
                    return i;
                else if (i * i != n)
                    factors.Add(n / i);
            }
        }

        if (k <= factors.Count)
            return factors[^k];
        else
            return -1;
    }
}