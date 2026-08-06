public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var factors = new List<int>();
        Generate(n, factor: 2);
        return result;

        void Generate(int value, int factor)
        {
            if (factors.Count > 0)
                result.Add([..factors, value]);

            var maxFactor = (int)Math.Sqrt(value);

            for (; factor <= maxFactor; factor++)
            {
                if (value % factor == 0)
                {
                    factors.Add(factor);
                    Generate(value / factor, factor);
                    factors.RemoveAt(factors.Count - 1);
                }
            }
        }
    }
};