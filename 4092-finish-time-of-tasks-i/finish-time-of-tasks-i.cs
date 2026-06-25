public class Solution
{
    public long FinishTime(int n, int[][] edges, int[] baseTime)
    {
        var children = BuildAdjacencyArr();
        return FinishTimeDfs(node: 0);

        long FinishTimeDfs(int node)
        {
            if (children[node].Count == 0)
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

        List<int>[] BuildAdjacencyArr()
        {
            var arr = new List<int>[n];
            for (var i = 0; i < n; i++)
                arr[i] = new(2);

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                arr[u].Add(v);
            }

            return arr;
        }
    }
}