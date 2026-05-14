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
                var quietCurr = quiet[answer[curr]];
                var quietNext = quiet[answer[next]];

                if (quietNext > quietCurr)
                    answer[next] = answer[curr];

                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return answer;

        (List<int>[], int[]) ProcessGraph()
        {
            var adj = new List<int>[n];
            var indegree = new int[n];

            for (var i = 0; i < n; i++)
            {
                adj[i] = new List<int>();
            }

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