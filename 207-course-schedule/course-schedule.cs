using static Solution.State;

public class Solution
{
    public enum State : byte { Pending = 0, Current, Visited }

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var state = new State[numCourses];
        var stack = new Stack<(int Course, bool Done)>();

        for (var i = 0; i < numCourses; i++)
        {
            stack.Push((i, false));

            while (stack.TryPop(out var pop))
            switch ((pop.Course, state[pop.Course], pop.Done))
            {
                case (var course, Visited, false):
                    break;

                case (var course, Current, false):
                    return false;

                case (var course, Current, true):
                    state[course] = Visited;
                    break;

                case (var course, Pending, false):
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