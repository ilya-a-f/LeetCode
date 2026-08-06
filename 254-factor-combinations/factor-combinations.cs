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

            var maxFactor = Math.Sqrt(value);

            for (; factor <= maxFactor; factor++)
            {
                var (nextValue, rem) = int.DivRem(value, factor);
                if (rem != 0)
                    continue;

                factors.Add(factor);
                Generate(nextValue, factor);
                factors.RemoveAt(factors.Count - 1);
            }
        }
    }
};