public class Solution
{
    public int MinimumSemesters(int n, int[][] relations)
    {
        var semesters = 0;
        var coursesTaken = 0;
        var queue = new Queue<int>();
        var adj = BuildAdjacencyArr();
        var indegree = BuildIndegreeArr();

        for (var i = 1; i <= n; i++)
        {
            if (indegree[i] == 0)
            {
                queue.Enqueue(i);
                coursesTaken += 1;
            }
        }

        for (; queue.Count > 0; semesters++)
        for (var c = queue.Count; c > 0; c--)
        {
            var course = queue.Dequeue();

            foreach (var next in adj[course])
            {
                if (--indegree[next] == 0)
                {
                    queue.Enqueue(next);
                    coursesTaken += 1;
                }
            }
        }

        return coursesTaken == n ? semesters : -1;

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