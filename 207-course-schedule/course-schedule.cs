public class Solution
{
    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var stack = new Stack<(int, bool)>();
        var visited = new BitArray(numCourses);
        var current = new BitArray(numCourses);

        for (var i = 0; i < numCourses; i++)
            stack.Push((i, done: false));

        while (stack.Count != 0)
        {
            var (course, done) = stack.Pop();
            if (visited[course])
                continue;

            if (current[course])
            {
                if (!done)
                    return false;
            
                current[course] = false;
                visited[course] = true;
                continue;
            }
            
            current[course] = true;
            stack.Push((course, done: true));

            foreach (var next in adj[course])
            {
                if (!visited[next])
                    stack.Push((next, done: false));
            }
        }

        return true;

        int[][] BuildAdjacencyArr()
        {
            var degree = new int[numCourses];
            var arr = new int[numCourses][];

            foreach (var pre in prerequisites)
            {
                var a = pre[0];
                var b = pre[1];
                degree[b] += 1;
            }

            for (var i = 0; i < arr.Length; i++)
                arr[i] = new int[degree[i]];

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