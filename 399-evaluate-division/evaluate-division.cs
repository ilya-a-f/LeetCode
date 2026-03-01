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
                var a = equations[i][0];
                var b = equations[i][1];

                if (!dict.TryGetValue(a, out var listA))
                    dict[a] = listA = new();

                if (!dict.TryGetValue(b, out var listB))
                    dict[b] = listB = new();

                listA.Add((b, value));
                listB.Add((a, 1 / value));
            }

            return dict;
        }
    }
}