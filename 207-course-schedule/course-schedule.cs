public class Solution
{
    const int InProgress = 1;
    const int Completed = 2;

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        var adj = BuildAdjacencyArr();
        var state = new int[numCourses];
        var stack = new Stack<(int course, bool done)>();

        for (var i = 0; i < numCourses; i++)
            stack.Push((i, done: false));

        while (stack.TryPop(out var pop))
        {
            switch (pop)
            {
                case (var course, _) when state[course] == Completed:
                    break;
                
                case (var course, false) when state[course] == InProgress:
                    return false;

                case (var course, done: true):
                    state[course] = Completed;
                    break;

                case (var course, done: false):
                    state[course] = InProgress;
                    stack.Push((course, done: true));

                    foreach (var next in adj[course])
                        stack.Push((next, done: false));

                    break;
                
                default:
                    throw new InvalidOperationException("Unknown state");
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