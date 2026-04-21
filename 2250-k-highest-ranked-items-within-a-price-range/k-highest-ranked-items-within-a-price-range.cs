using Rank = (int Distance, int Price, int Row, int Col);
using Coords = (int Row, int Col);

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

        var visited = new bool[m, n];
        var queue = new Queue<Coords>();
        var candidates = new List<Rank>();

        TryEnqueue(start[0], start[1]);

        for (var distance = 0; queue.Count > 0; distance++)
        {
            for (var count = queue.Count; count > 0; count--)
            {
                var (row, col) = queue.Dequeue();
                var price = grid[row][col];

                if (low <= price && price <= high)
                {
                    var candidate = (distance, price, row, col);
                    candidates.Add(candidate);
                }

                foreach (var (dr, dc) in Steps)
                {
                    TryEnqueue(row + dr, col + dc);
                }
            }

            if (candidates.Count >= k)
                break;
        }

        return CollectResult();

        void TryEnqueue(int row, int col)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return;

            if (grid[row][col] == Wall ||
                visited[row, col])
                return;

            queue.Enqueue((row, col));
            visited[row, col] = true;
        }

        List<IList<int>> CollectResult()
        {
            candidates.Sort();

            var result = new List<IList<int>>(k);

            foreach (var (_, _, row, col) in candidates)
            {
                result.Add(new[] { row, col });

                if (result.Count >= k)
                    break;
            }

            return result;
        }
    }
}