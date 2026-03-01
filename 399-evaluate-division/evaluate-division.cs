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
            result[i] = FindAnswer(c, d);
        }

        return result;

        double FindAnswer(string source, string target)
        {
            if (!dict.ContainsKey(source) ||
                !dict.ContainsKey(target))
                return NotDetermined;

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
                    return NotDetermined;

                foreach (var (next, value) in list)
                {
                    if (visisted.Add(next))
                        queue.Enqueue((next, answer * value));
                }
            }

            return NotDetermined;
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