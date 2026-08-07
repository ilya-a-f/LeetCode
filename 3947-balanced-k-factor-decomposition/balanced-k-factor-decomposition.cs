public class Solution
{
    public int[] MinDifference(int n, int k)
    {
        var result = new int[k];
        Array.Fill(result, 1);
        result[^1] = n;

        var factors = new List<int>(k);
        Search(n, factor: 1);
        return result;

        void Search(int remaining, int factor)
        {
            if (factors.Count + 1 == k)
            {
                factors.Add(remaining);

                var resDifference = result[^1] - result[0];
                var curDifference = factors[^1] - factors[0];

                if (curDifference < resDifference)
                    factors.CopyTo(result);

                factors.RemoveAt(factors.Count - 1);
                return;
            }

            for (; factor * factor <= remaining; factor++)
            {
                var (quotient, remainder) = int.DivRem(remaining, factor);

                if (remainder == 0)
                {
                    factors.Add(factor);
                    Search(quotient, factor);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
}