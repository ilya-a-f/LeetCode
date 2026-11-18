public class Solution
{
    public int KthFactor(int n, int k)
    {
        var factors = new List<int>();
        var factor = 1;

        while (factor * factor < n)
        {
            if (n % factor == 0)
            {
                factors.Add(n / factor);

                if (--k == 0)
                    return factor;
            }

            factor++;
        }

        if (factor * factor == n)
            factors.Add(factor);

        if (k <= factors.Count)
            return factors[^k];
        else
            return -1;
    }
}