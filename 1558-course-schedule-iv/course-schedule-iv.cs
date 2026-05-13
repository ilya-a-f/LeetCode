public class Solution
{
    public IList<bool> CheckIfPrerequisite(
        int numCourses, int[][] prerequisites, int[][] queries)
    {
        var adj = BuildAdjacencyArr();
        var indegree = BuildIndegreeArr();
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
            foreach (var next in adj[curr])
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

        int[] BuildIndegreeArr()
        {
            var degree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                degree[a]++;
            }

            return degree;
        }

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[numCourses][];
            var degree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                degree[b]++;
            }

            for (var i = 0; i < numCourses; i++)
            {
                var n = degree[i];
                arr[i] = new int[n];
            }

            Array.Clear(degree);

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                var index = degree[b]++;
                arr[b][index] = a;
            }

            return arr;
        }
    }
}