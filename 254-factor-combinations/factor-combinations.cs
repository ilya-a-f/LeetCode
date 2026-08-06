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

            var last = current.ElementAtOrDefault(^1);
            var start = Math.Max(factor, last);

            for (var i = start; i <= value; i++)
            {
                if (value % i == 0)
                {
                    current.Add(i);
                    Generate(value / i, factor);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }
    }
}