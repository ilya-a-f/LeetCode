public class Solution
{
    public long FinishTime(int n, int[][] edges, int[] baseTime)
    {
        var children = BuildAdjacencyArr();
        return Dfs(0);

        long Dfs(int node)
        {
            if (children[node].Count == 0)
                return baseTime[node];

            var earliest = long.MaxValue;
            var latest = long.MinValue;

            foreach (var child in children[node])
            {
                var childFinishTime = Dfs(child);
                earliest = Math.Min(earliest, childFinishTime);
                latest = Math.Max(latest, childFinishTime);
            }

            var ownDuration = (latest - earliest) + baseTime[node];
            return latest + ownDuration;
        }

        List<int>[] BuildAdjacencyArr()
        {
            var arr = new List<int>[n];
            for (var i = 0; i < n; i++)
                arr[i] = new();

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