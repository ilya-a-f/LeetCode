public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var factors = new List<int>();
        Factorize(n, factor: 2);
        return result;

        void Factorize(int value, int factor)
        {
            for (; factor * factor <= value; factor++)
            {
                if (value % factor == 0)
                {
                    factors.Add(factor);
                    var remaining = value / factor;
                    Factorize(remaining, factor);
                    result.Add([..factors, remaining]);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
};