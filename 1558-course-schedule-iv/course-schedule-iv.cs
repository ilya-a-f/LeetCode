public class Solution
{
    public IList<bool> CheckIfPrerequisite(
        int numCourses, int[][] prerequisites, int[][] queries)
    {
        var (adjacency, indegree) = ProcessGraph();
        var result = new bool[queries.Length];
        var pre = new BitArray[numCourses];
        var queue = new Queue<int>();

        for (var i = 0; i < numCourses; i++)
        {
            pre[i] = new(numCourses);
            pre[i][i] = true;

            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.TryDequeue(out var curr))
        {
            foreach (var next in adjacency[curr])
            {
                pre[next].Or(pre[curr]);

                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }        

        for (var j = 0; j < queries.Length; j++)
        {
            var u = queries[j][0];
            var v = queries[j][1];
            result[j] = pre[u][v];
        }

        return result;

        (int[][] Adjacency, int[] Indegree) ProcessGraph()
        {
            var adjacency = new int[numCourses][];
            var outdegree = new int[numCourses];
            var indegree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                outdegree[b]++;
                indegree[a]++;
            }

            for (var i = 0; i < numCourses; i++)
            {
                var n = outdegree[i];
                adjacency[i] = new int[n];
            }

            Array.Clear(outdegree);

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                var index = outdegree[b]++;
                adjacency[b][index] = a;
            }

            return (adjacency, indegree);
        }
    }
}