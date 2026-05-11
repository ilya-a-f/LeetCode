public class Solution
{
    public int MinimumSemesters(int n, int[][] relations)
    {
        var indegree = BuildIndegreeArr();
        var adj = BuildAdjacencyArr();
        var queue = new Queue<int>();

        for (var i = 1; i <= n; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        var result = 0;

        while (queue.Count > 0)
        {
            result += 1;

            for (var count = queue.Count; count > 0; count--)
            {
                var course = queue.Dequeue();

                foreach (var nextCourse in adj[course])
                {
                    if (--indegree[nextCourse] == 0)
                        queue.Enqueue(nextCourse);
                }
            }
        }

        for (var i = 1; i <= n; i++)
        {
            if (indegree[i] != 0)
                return -1;
        }

        return result;

        int[] BuildIndegreeArr()
        {
            var indegree = new int[n + 1];

            foreach (var relation in relations)
            {
                var nextCourse = relation[1];
                indegree[nextCourse] += 1;
            }

            return indegree;
        }

        int[][] BuildAdjacencyArr()
        {
            var adj = new int[n + 1][];
            var outdegree = new int[n + 1];

            foreach (var relation in relations)
            {
                var prevCourse = relation[0];
                var nextCourse = relation[1];
                outdegree[prevCourse] += 1;
            }

            for (var i = 1; i <= n; i++)
            {
                adj[i] = new int[outdegree[i]];
            }
            
            Array.Clear(outdegree);

            foreach (var relation in relations)
            {
                var prevCourse = relation[0];
                var nextCourse = relation[1];
                var index = outdegree[prevCourse]++;
                adj[prevCourse][index] = nextCourse;
            }

            return adj;
        }
    }
}