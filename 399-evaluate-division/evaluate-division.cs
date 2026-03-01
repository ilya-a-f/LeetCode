public class Solution
{
    public double[] CalcEquation(
        IList<IList<string>> equations,
        double[] values,
        IList<IList<string>> queries)
    {
        var dict = new Dictionary<string, List<(string, double)>>();

        for (var i = 0; i < equations.Count; i++)
        {
            var value = values[i];
            var equation = equations[i];
            dict.TryAdd(equation[0], new());
            dict.TryAdd(equation[1], new());
            dict[equation[0]].Add((equation[1], value));
            dict[equation[1]].Add((equation[0], 1 / value));
        }

        var result = new double[queries.Count];
        for (var i = 0; i < queries.Count; i++)
        {
            var c = queries[i][0];
            var d = queries[i][1];
            result[i] = FindAnswer(null, c, c, d, 1) ?? -1;
        }

        return result;

        double? FindAnswer(string prev, string curr, string source, string target, double value)
        {
            if (!dict.TryGetValue(curr, out var list))
                return null;

            if (curr == target)
                return value;

            if (curr == source && prev != null)
                return null;
            
            foreach (var next in list)
            {
                if (next.Item1 == prev)
                    continue;
                
                var answer = FindAnswer(curr, next.Item1, source, target, value * next.Item2);
                if (answer != null)
                    return answer;
            }

            return null;
        }
    }
}