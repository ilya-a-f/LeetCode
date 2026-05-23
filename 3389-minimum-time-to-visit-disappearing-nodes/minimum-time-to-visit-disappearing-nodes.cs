public class Solution
{
    public int[] MinimumTime(int n, int[][] edges, int[] disappear)
    {
        var queue = new PriorityQueue<int, int>();
        var adj = BuildAdjacencyArr();
        var result = new int[n];

        Array.Fill(result, int.MaxValue);
        queue.Enqueue(0, 0);
        result[0] = 0;

        while (queue.TryDequeue(out var currNode, out var currTime))
        {               
            if (result[currNode] < currTime)
                continue;
                
            foreach (var (nextNode, length) in adj[currNode])
            {
                var nextTime = currTime + length;

                if (disappear[nextNode] > nextTime &&
                    result[nextNode] > nextTime)
                {
                    queue.Enqueue(nextNode, nextTime);
                    result[nextNode] = nextTime;
                }
            }
        }

        for (var i = 0; i < n; i++)
        {
            if (result[i] == int.MaxValue)
                result[i] = -1;
        }

        return result;

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var length = edge[2];
                arr[u].Add((v, length));
                arr[v].Add((u, length));
            }

            return arr;
        }
    }
}