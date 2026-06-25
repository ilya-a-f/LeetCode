public class Solution
{
    public long FinishTime(int n, int[][] edges, int[] baseTime)
    {
        var children = GetChildren();
        return FinishTimeDfs(root: 0);

        long FinishTimeDfs(int root)
        {
            // Iterative post-order DFS: prevents StackOverflowException on deep trees (n ≤ 10^5)
            var finishTimeCache = new long[n];
            var childIdx = new int[n];   // tracks the next unprocessed child index per node
            var stack = new Stack<int>();
            stack.Push(root);

            while (stack.Count > 0)
            {
                var node = stack.Peek();

                if (children[node].Length == 0)
                {
                    // Leaf: no children to wait for, resolve immediately
                    finishTimeCache[node] = baseTime[node];
                    stack.Pop();
                    continue;
                }

                if (childIdx[node] < children[node].Length)
                {
                    // Descend into the next unprocessed child; advance pointer in-place
                    stack.Push(children[node][childIdx[node]++]);
                }
                else
                {
                    // All children resolved: aggregate their cached finish times
                    var latest = long.MinValue;
                    var earliest = long.MaxValue;

                    foreach (var child in children[node])
                    {
                        latest = Math.Max(latest, finishTimeCache[child]);
                        earliest = Math.Min(earliest, finishTimeCache[child]);
                    }

                    var ownDuration = (latest - earliest) + baseTime[node];
                    finishTimeCache[node] = latest + ownDuration;
                    stack.Pop();
                }
            }

            return finishTimeCache[root];
        }

        int[][] GetChildren()
        {
            var arr = new int[n][];
            var degree = new int[n];

            foreach (var edge in edges)
            {
                degree[edge[0]]++;  // only parent's out-degree needed; removed unused var v
            }

            for (var i = 0; i < n; i++)
            {
                arr[i] = new int[degree[i]];
            }

            Array.Clear(degree);

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                arr[u][degree[u]++] = v;
            }

            return arr;
        }
    }
}