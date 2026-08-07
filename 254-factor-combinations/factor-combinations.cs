public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var factors = new List<int>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int num, int factor)
        {
            for (; factor * factor <= num; factor++)
            {
                var (quotient, remainder) = int.DivRem(num, factor);

                if (remainder == 0)
                {
                    factors.Add(factor);
                    Factorize(quotient, factor);
                    result.Add([..factors, quotient]);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
};