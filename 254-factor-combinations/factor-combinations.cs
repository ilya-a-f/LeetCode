public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var factors = new List<int>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int remaining, int factor)
        {
            if (factors.Count > 0)
                result.Add([..factors, remaining]);

            for (; factor * factor <= remaining; factor++)
            {
                if (remaining % factor == 0)
                {
                    factors.Add(factor);
                    Factorize(remaining / factor, factor);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
};