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

        (int[][], int[]) ProcessGraph()
        {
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