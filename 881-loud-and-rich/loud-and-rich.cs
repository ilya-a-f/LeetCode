public class Solution
{
    public int[] LoudAndRich(int[][] richer, int[] quiet)
    {
        var n = quiet.Length;
        var answer = new int[n];
        var queue = new Queue<int>();
        var (adj, indegree) = ProcessGraph(richer, n);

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
                if (quiet[answer[next]] > quiet[answer[curr]])
                    answer[next] = answer[curr];

                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return answer;

        static (List<int>[], int[]) ProcessGraph(int[][] edges, int n)
        {
            var adj = new List<int>[n];
            var indegree = new int[n];

            for (var i = 0; i < n; i++)
            {
                adj[i] = new List<int>();
            }

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a].Add(b);
                indegree[b]++;
            }

            return (adj, indegree);
        }
    }
}