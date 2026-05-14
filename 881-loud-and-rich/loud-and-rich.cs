public class Solution
{
    public int[] LoudAndRich(int[][] richer, int[] quiet)
    {
        var (adj, indegree) = ProcessGraph();
        var answer = new int[quiet.Length];
        var queue = new Queue<int>();

        for (var i = 0; i < quiet.Length; i++)
        {
            answer[i] = i;

            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.TryDequeue(out var curr))
        {
            foreach (var next in adj[curr])
            {
                ref var c = ref answer[curr];
                ref var n = ref answer[next];

                if (quiet[n] > quiet[c])
                    n = c;

                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return answer;

        (int[][], int[]) ProcessGraph()
        {
            var n = quiet.Length;
            var arr = new int[n][];
            var indegree = new int[n];
            var outdegree = new int[n];

            foreach (var r in richer)
            {
                var a = r[0];
                var b = r[1];
                indegree[b]++;
                outdegree[a]++;
            }

            for (var i = 0; i < n; i++)
            {
                var size = outdegree[i];
                arr[i] = new int[size];
            }

            Array.Clear(outdegree);

            foreach (var r in richer)
            {
                var a = r[0];
                var b = r[1];
                var index = outdegree[a]++;
                arr[a][index] = b;
            }

            return (arr, indegree);
        }
    }
}