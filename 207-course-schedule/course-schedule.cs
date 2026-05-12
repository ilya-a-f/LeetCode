public class Solution
{
    const byte Pending = 0;
    const byte Current = 1;
    const byte Visited = 2;

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var state = new byte[numCourses];
        var stack = new Stack<(int course, bool done)>();

        for (var i = 0; i < numCourses; i++)
        {
            if (state[i] == Visited)
                continue;

            stack.Push((i, false));

            while (stack.Any())
            switch (stack.Pop())
            {
                case (var course, false) when state[course] == Visited:
                    break;

                case (var course, false) when state[course] == Current:
                    return false;

                case (var course, true) when state[course] == Current:
                    state[course] = Visited;
                    break;

                case (var course, false) when state[course] == Pending:
                    state[course] = Current;
                    stack.Push((course, true));

                    foreach (var next in adj[course])
                        stack.Push((next, false));

                    break;

                default:
                    throw new Exception("Unknown state");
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