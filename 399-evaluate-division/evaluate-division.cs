public class Solution
{
    const double NotDetermined = -1.0;

    public double[] CalcEquation(
        IList<IList<string>> equations, double[] values,
        IList<IList<string>> queries)
    {
        var dict = GetAdjacencyDictionary();
        var result = new double[queries.Count];

        for (var i = 0; i < result.Length; i++)
            result[i] = Evaluate(queries[i]);

        return result;

        double Evaluate(IList<string> query)
        {
            var source = query[0];
            var target = query[1];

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
                //dict[source].TryAdd(curr, answer);
                //dict[curr].TryAdd(source, 1 / answer);

                if (curr == target)
                    return answer;

                foreach (var (next, value) in dict[curr])
                {
                    if (visisted.Add(next))
                        queue.Enqueue((next, answer * value));
                }
            }

            return NotDetermined;
        }

        Dictionary<string, Dictionary<string, double>> GetAdjacencyDictionary()
        {
            var dict = new Dictionary<string, Dictionary<string, double>>();

            for (var i = 0; i < equations.Count; i++)
            {
                var value = values[i];
                var a = equations[i][0];
                var b = equations[i][1];

                if (!dict.TryGetValue(a, out var listA))
                    dict[a] = listA = new();

                if (!dict.TryGetValue(b, out var listB))
                    dict[b] = listB = new();

                listA.Add(b, value);
                listB.Add(a, 1 / value);
            }

            return dict;
        }
    }
}