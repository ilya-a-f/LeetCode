public class Solution
{
    public int[] MinDifference(int n, int k)
    {
        var resDifference = int.MaxValue;
        var factors = new List<int>();
        var result = new int[k];
        Array.Fill(result, 1);
        result[^1] = n;
        Search(n, 1);
        return result;

        void Search(int remaining, int factor)
        {
            if (factors.Count == k - 1)
            {
                factors.Add(remaining);

                var maxDifference = factors[^1] - factors[0];

                if (resDifference > maxDifference)
                {
                    resDifference = maxDifference;
                    result = [..factors];
                }

                factors.RemoveAt(factors.Count - 1);
                return;
            }

            //if (curDifference > resDifference)
              //  return;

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