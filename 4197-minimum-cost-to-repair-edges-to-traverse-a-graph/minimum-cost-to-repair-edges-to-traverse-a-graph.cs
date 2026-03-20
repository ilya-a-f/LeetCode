public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        var list = BuildAdjacencyList(out var weights);
        var queue = new Queue<int>();
        var visited = new bool[n];        

        // Binary search over sorted edge-weight indices, not raw [minW, maxW] integer range
        var left = 0;
        var right = weights.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckCost(weights[mid]))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left > weights.Length - 1 ? -1 : weights[left];

        bool CheckCost(int money)
        {
            queue.Clear();
            queue.Enqueue(0);
            Array.Fill(visited, false);
            visited[0] = true;

            for (var distance = 0; distance < k; distance++)
            for (var count = queue.Count; count > 0; count--)
            {
                var curr = queue.Dequeue();

                foreach (var (next, cost) in list[curr])
                {
                    if (visited[next] || cost > money)
                        continue;

                    if (next == n - 1)
                        return true;

                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }

            return false;
        }

        List<(int Next, int Cost)>[] BuildAdjacencyList(out int[] weights)
        {
            var list = new List<(int Next, int Cost)>[n];
            var rawWeights = new int[edges.Length]; // Collect weights for sorted binary search

            for (var i = 0; i < n; i++)
                list[i] = new();

            for (var i = 0; i < edges.Length; i++)
            {
                var u = edges[i][0];
                var v = edges[i][1];
                var w = edges[i][2];
                list[u].Add((v, w));
                list[v].Add((u, w));
                rawWeights[i] = w;
            }

            Array.Sort(rawWeights); // Sort once; binary search operates on indices
            weights = rawWeights;
            return list;
        }
    }
}