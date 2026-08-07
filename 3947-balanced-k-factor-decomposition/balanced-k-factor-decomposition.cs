public class Solution
{
    public int[] MinDifference(int n, int k)
    {
        var result = new int[k];
        Array.Fill(result, 1);
        result[^1] = n;

        // Precompute all divisors of n once in O(sqrt(n)) instead of trial-dividing every integer at every recursion level
        var divisors = GetSortedDivisors(n);

        var factors = new List<int>();
        Search(n, factor: 1);
        return result;

        void Search(int remaining, int factor)
        {
            if (factors.Count + 1 == k)
            {
                factors.Add(remaining);

                var resDifference = result[^1] - result[0];
                var curDifference = factors[^1] - factors[0];

                if (resDifference > curDifference)
                    factors.CopyTo(result);

                factors.RemoveAt(factors.Count - 1);
                return;
            }

            // Binary search for the first divisor >= factor, so we only iterate real divisors instead of every integer
            var start = LowerBound(divisors, factor);

            for (var i = start; i < divisors.Length && divisors[i] * divisors[i] <= remaining; i++)
            {
                var candidate = divisors[i];

                if (remaining % candidate == 0) // candidate must also divide the current remaining value
                {
                    factors.Add(candidate);
                    Search(remaining / candidate, candidate);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }

    // Collects every divisor of n once in O(sqrt(n)) time, then sorts them for reuse across the whole recursion
    private static int[] GetSortedDivisors(int n)
    {
        var divisors = new List<int>();

        for (var i = 1; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                divisors.Add(i);
                if (i != n / i)
                    divisors.Add(n / i);
            }
        }

        divisors.Sort();
        return divisors.ToArray();
    }

    // Standard lower-bound binary search: first index whose divisor is >= target
    private static int LowerBound(int[] divisors, int target)
    {
        int lo = 0, hi = divisors.Length;

        while (lo < hi)
        {
            var mid = (lo + hi) / 2;
            if (divisors[mid] < target) lo = mid + 1;
            else hi = mid;
        }

        return lo;
    }
}