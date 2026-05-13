public class Solution
{
    public int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var indegree = BuildIndegreeArr();

        var queue = new Queue<int>();
        var result = new List<int>(numCourses);

        for (var i = 0; i < numCourses; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.TryDequeue(out var course))
        {
            result.Add(course);

            foreach (var next in adj[course])
            {
                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return result.Count == numCourses ? [..result] : [];

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[numCourses][];
            var outdegree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                outdegree[b]++;
            }

            for (var i = 0; i < numCourses; i++)
            {
                var n = outdegree[i];
                arr[i] = new int[n];
            }

            Array.Clear(outdegree);

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                var index = outdegree[b]++;
                arr[b][index] = a;
            }

            return arr;
        }

        int[] BuildIndegreeArr()
        {
            var indegree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                indegree[a]++;
            }

            return indegree;
        }
    }
}