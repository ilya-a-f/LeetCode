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
            if (value == 1)
            {
                if (current.Count > 1)
                    result.Add([..current]);

                return;
            }

            if (current.Count > 0)
            {
                current.Add(value);
                Generate(1, factor);
                current.RemoveAt(current.Count - 1);
            }

            for (var i = factor; i <= Math.Sqrt(value); i++)
            {
                if (value % i == 0)
                {
                    current.Add(i);
                    var nextFactor = Math.Max(i, factor);
                    Generate(value / i, nextFactor);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
};