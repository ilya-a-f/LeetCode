public class Solution
{
    public int KthFactor(int n, int k)
    {
        var i = 1;
        var factors = new List<int>();

        for (; i * i < n; i++)
        {
            var (factor, rem) = int.DivRem(n, i);

            if (rem != 0)
                continue;

            if (--k == 0)
                return i;

            factors.Add(factor);
        }

        if (i * i == n)
            factors.Add(i);

        return k <= factors.Count ? factors[^k] : -1;
    }
}