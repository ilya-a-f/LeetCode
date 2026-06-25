public class Solution
{
    public long FinishTime(int n, int[][] edges, int[] baseTime)
    {
        var children = GetChildren();
        return FinishTimeDfs(node: 0);

        long FinishTimeDfs(int node)
        {
            if (children[node].Length == 0)
                return baseTime[node];

            var latest = long.MinValue;
            var earliest = long.MaxValue;

            foreach (var child in children[node])
            {
                var childFinishTime = FinishTimeDfs(child);
                latest = Math.Max(latest, childFinishTime);
                earliest = Math.Min(earliest, childFinishTime);
            }

            var ownDuration = (latest - earliest) + baseTime[node];
            var finishTime = latest + ownDuration;
            return finishTime;
        }

        int[][] GetChildren()
        {
            var arr = new int[n][];
            var degree = new int[n];

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                degree[u]++;
            }

            for (var i = 0; i < n; i++)
            {
                if (degree[i] == 0)
                    arr[i] = Array.Empty<int>();
                else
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