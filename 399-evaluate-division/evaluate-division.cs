public class Solution
{
    const double NotDetermined = -1.0;

    public double[] CalcEquation(
        IList<IList<string>> equations,
        double[] values,
        IList<IList<string>> queries)
    {
        var dict = BuildDict();
        var result = new double[queries.Count];

        for (var i = 0; i < queries.Count; i++)
        {
            var c = queries[i][0];
            var d = queries[i][1];

            if (!dict.ContainsKey(c) || !dict.ContainsKey(d))
                result[i] = NotDetermined;
            else
                result[i] = FindAnswer(c, d) ?? NotDetermined;
        }

        return result;

        double? FindAnswer(string source, string target)
        {
            var queue = new Queue<(string, double)>();
            var visisted = new HashSet<string>();
            queue.Enqueue((source, 1));
            visisted.Add(source);

            while (queue.Count > 0)
            {
                var (curr, answer) = queue.Dequeue();
                if (curr == target)
                    return answer;

                if (!dict.TryGetValue(curr, out var list))
                    return null;

                foreach (var (next, value) in list)
                {
                    if (visisted.Add(next))
                        queue.Enqueue((next, answer * value));
                }
            }

            return null;
        }

        Dictionary<string, List<(string, double)>> BuildDict()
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

            return dict;
        }
    }
}