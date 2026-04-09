public class Solution
{
    public IList<int> RemainingMethods(int n, int k, int[][] invocations)
    {
        var adj = BuildAdjacencyArray();
        var suspicious = GetSuspicious();

        foreach (var invocation in invocations)
        {
            var a = invocation[0];
            var b = invocation[1];

            if (suspicious.Contains(b) && !suspicious.Contains(a))
                return Enumerable.Range(0, n).ToList();
        }

        return Enumerable.Range(0, n)
            .Except(suspicious)
            .ToList();

        HashSet<int> GetSuspicious()
        {
            var suspicious = new HashSet<int>();
            var queue = new Queue<int>();
            suspicious.Add(k);
            queue.Enqueue(k);

            while (queue.TryDequeue(out var curr))
            {
                foreach (var next in adj[curr])
                {
                    if (suspicious.Add(next))
                        queue.Enqueue(next);
                }
            }

            return suspicious;
        }

        List<int>[] BuildAdjacencyArray()
        {
            var adj = new List<int>[n];
            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var invocation in invocations)
            {
                var a = invocation[0];
                var b = invocation[1];
                adj[a].Add(b);
            }

            return adj;
        }
    }
}