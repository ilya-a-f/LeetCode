public class Solution
{
    public int[] LoudAndRich(int[][] richer, int[] quiet)
    {
        var n = quiet.Length;
        var answer = new int[n];
        var queue = new Queue<int>();
        var (adj, indegree) = ProcessGraph();

        for (var i = 0; i < n; i++)
        {
            answer[i] = i;

            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.TryDequeue(out var curr))
        {
            foreach (var next in adj[curr])
            {
                var currPerson = answer[curr];
                var nextPerson = answer[next];

                if (quiet[nextPerson] > quiet[currPerson])
                    answer[next] = answer[curr];

                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return answer;

        (List<int>[], int[]) ProcessGraph()
        {
            // List<int>[] allows direct appending — eliminates the outdegree array entirely
            var adj = new List<int>[n];
            var indegree = new int[n];

            for (var i = 0; i < n; i++)
                adj[i] = new List<int>();   // Pre-initialize each list once

            // Single pass builds both the adjacency list and indegrees simultaneously,
            // replacing the original two-pass approach and the Array.Clear reset
            foreach (var r in richer)
            {
                var a = r[0];
                var b = r[1];
                indegree[b]++;
                adj[a].Add(b);
            }

            return (adj, indegree);
        }

    }
}