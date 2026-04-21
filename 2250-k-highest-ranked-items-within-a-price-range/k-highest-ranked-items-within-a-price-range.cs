using Rank = (int distance, int price, int row, int col);

public class Solution
{
    const int Wall = 0;
    const int Empty = 1;

    static readonly (int, int)[] Steps =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public IList<IList<int>> HighestRankedKItems(
        int[][] grid, int[] pricing, int[] start, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var low = pricing[0];
        var high = pricing[1];

        var pq = new PriorityQueue<(int, int), Rank>(k + 1);
        var queue = new Queue<(int, int)>();
        var visited = new bool[m, n];

        TryEnqueue(start[0], start[1]);

        for (var distance = 0; queue.Count > 0; distance++)
        for (var count = queue.Count; count > 0; count--)
        {
            var (row, col) = queue.Dequeue();
            var price = grid[row][col];

            if (low <= price && price <= high)
            {
                var rank = new Rank(-distance, -price, -row, -col);
                pq.Enqueue((row, col), rank);

                if (pq.Count > k)
                    pq.Dequeue();
            }

            foreach (var (dr, dc) in Steps)
                TryEnqueue(row + dr, col + dc);
        }

        var result = new List<IList<int>>();
        while (pq.Count > 0)
        {
            var (row, col) = pq.Dequeue();
            result.Add([row, col]);
        }

        result.Reverse();
        return result;

        void TryEnqueue(int row, int col)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return;

            if (grid[row][col] == Wall ||
                visited[row, col])
                return;

            visited[row, col] = true;
            queue.Enqueue((row, col));
        }
    }
}