public class Solution
{
    public IList<IList<int>> GetFactors(int n)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        Generate(n, factor: 2);
        return result;

        void Generate(int value, int factor)
        {
            if (current.Count > 0)
                result.Add([..current, value]);

            if (current.Count > 1 && value == 1)
                result.Add([..current]);

            var maxFactor = Math.Sqrt(value);

            for (var i = factor; i <= maxFactor; i++)
            {
                var (nextValue, rem) = int.DivRem(value, i);
                if (rem != 0)
                    continue;

                current.Add(i);
                var nextFactor = Math.Max(i, factor);
                Generate(nextValue, nextFactor);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
};