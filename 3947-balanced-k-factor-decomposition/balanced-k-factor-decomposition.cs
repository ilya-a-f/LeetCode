public class Solution
{
    public int[] MinDifference(int n, int k)
    {
        var result = new int[k];
        Array.Fill(result, 1);
        result[^1] = n;

        var factors = new List<int>([n]);
        Search(factor: 1, factors);
        return result;

        void Search(int factor, List<int> factors)
        {
            var maxDifference = factors[^1] - factors[0];
            var resDifference = result[^1] - result[0];
            var curDifference = factor - factors[0];

            if (factors.Count == k)
            {
                if (resDifference > maxDifference)
                {
                    resDifference = maxDifference;
                    result = [..factors];
                }
            }

            var remaining = factors[^1];
            factors.RemoveAt(factors.Count - 1);

            if (factors.Count == k || curDifference > resDifference)
                return;

            for (; factor * factor <= remaining; factor++)
            {
                var (quotient, remainder) = int.DivRem(remaining, factor);

                if (remainder == 0)
                {
                    factors.Add(factor);
                    factors.Add(quotient);
                    Search(factor, factors);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
}