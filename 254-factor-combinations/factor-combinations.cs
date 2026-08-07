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
                var (quotient, remainder) = int.DivRem(value, factor);
                if (remainder != 0)
                    continue;
                
                factors.Add(factor);
                //var remainder = value / factor;
                result.Add([..factors, quotient]);
                Factorize(quotient, factor);
                factors.RemoveAt(factors.Count - 1);
            }
        }
    }
};