public class Solution
{
    public IList<int> RemainingMethods(int n, int k, int[][] invocations)
    {
        var adj = BuildAdjacencyArray();
        var suspicious = GetSuspicious();                   // bool[] replaces HashSet<int>

        // Scan raw invocations directly: single flat loop vs. nested adj iteration
        foreach (var inv in invocations)
            if (!suspicious[inv[0]] && suspicious[inv[1]])
                return Enumerable.Range(0, n).ToList();

        // Build remaining only after passing boundary check; pre-size to avoid resizing
        var remaining = new List<int>(n);
        for (var i = 0; i < n; i++)
            if (!suspicious[i])                             // O(1) direct index vs. HashSet lookup
                remaining.Add(i);

        return remaining;

        bool[] GetSuspicious()
        {
            var suspicious = new bool[n];                   // contiguous memory: cache-friendlier than HashSet
            var queue = new Queue<int>();
            suspicious[k] = true;
            queue.Enqueue(k);

            while (queue.TryDequeue(out var curr))
            {
                foreach (var next in adj[curr])
                {
                    if (!suspicious[next])                  // replaces HashSet.Add() return-value trick
                    {
                        suspicious[next] = true;
                        queue.Enqueue(next);
                    }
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