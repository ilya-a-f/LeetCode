using Candidate = (int Price, int Row, int Col);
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

        // 1D flat array avoids the CLR overhead of 2D array element access
        var visited = new bool[m * n];
        var queue = new Queue<Coords>();
        var result = new List<IList<int>>(k);
        var candidates = new List<Candidate>();

        TryEnqueue(start[0], start[1]);

        for (var distance = 0; queue.Count > 0; distance++)
        {
            candidates.Clear();

            for (var count = queue.Count; count > 0; count--)
            {
                var (row, col) = queue.Dequeue();
                var price = grid[row][col];

                if (low <= price && price <= high)
                {
                    var candidate = (price, row, col);
                    candidates.Add(candidate);
                }

                foreach (var (dr, dc) in Steps)
                {
                    TryEnqueue(row + dr, col + dc);
                }
            }

            var remaining = k - result.Count;

            if (candidates.Count <= remaining)
            {
                // All candidates at this level are needed; full sort is optimal here
                candidates.Sort();
                foreach (var (_, row, col) in candidates)
                    result.Add([row, col]);
            }
            else
            {
                // Only 'remaining' items needed from this level; bounded max-heap
                // partial sort reduces O(c·log c) to O(c·log(remaining))
                var maxHeap = new PriorityQueue<Candidate, Candidate>(
                    Comparer<Candidate>.Create((a, b) => b.CompareTo(a)));

                foreach (var c in candidates)
                {
                    maxHeap.Enqueue(c, c);
                    if (maxHeap.Count > remaining)
                        maxHeap.Dequeue(); // Evict the worst-ranked (largest) candidate
                }

                // Drain max-heap into buffer in ascending (best-rank-first) order
                var buf = new Candidate[remaining];
                for (var i = remaining - 1; i >= 0; i--)
                    buf[i] = maxHeap.Dequeue();

                foreach (var (_, row, col) in buf)
                    result.Add([row, col]);

                return result; // Exactly k items collected; exit immediately
            }

            if (result.Count == k)
                return result;
        }

        return result;

        void TryEnqueue(int row, int col)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n)
                return;

            // Flat index replaces slower 2D visited[row, col] access
            var idx = row * n + col;

            if (grid[row][col] == Wall || visited[idx])
                return;

            queue.Enqueue((row, col));
            visited[idx] = true;
        }
    }
}