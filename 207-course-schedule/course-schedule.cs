public class Solution
{
    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var current = new bool[numCourses];
        var visited = new bool[numCourses];
        var stack = new Stack<(int course, bool done)>();

        for (var i = 0; i < numCourses; i++)
            stack.Push((i, done: false));

        while (stack.TryPop(out var pop))
        {
            var (course, done) = pop;
            visited[course] = true;

            if (done)
            {
                current[course] = false;
                continue;
            }

            current[course] = true;
            stack.Push((course, done: true));

            foreach (var next in adj[course])
            {
                if (current[next])
                    return false;

                if (!visited[next])
                    stack.Push((next, done: false));
            }
        }

        return true;

        int[][] BuildAdjacencyArr()
        {
            var arr = new int[numCourses][];
            var degree = new int[numCourses];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                degree[b] += 1;
            }

            for (var i = 0; i < arr.Length; i++)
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