public class Solution
{
    const char Your = '*';
    const char Food = '#';
    const char Free = 'O';
    const char Wall = 'X';

    static readonly (int, int)[] Moves =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int GetFood(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        // Pack (row, col) into a single int — halves per-element queue memory vs. (int, int)
        var queue = new Queue<int>();
        EnqueueStartLocation();

        for (var length = 0; queue.Count > 0; length++)
        for (var count = queue.Count; count > 0; count--)
        {
            var cell = queue.Dequeue();
            var r = cell / n;
            var c = cell % n;

            foreach (var (dr, dc) in Moves)
            {
                var row = r + dr;
                var col = c + dc;

                // 'X' now doubles as a visited marker — merges two original checks into one
                if (row < 0 || row >= m ||
                    col < 0 || col >= n ||
                    grid[row][col] == Wall)
                    continue;

                if (grid[row][col] == Food)
                    return length + 1;

                if (grid[row][col] == Free)
                {
                    grid[row][col] = Wall; // mark visited in-place; eliminates the bool[m,n] array
                    queue.Enqueue(row * n + col);
                }
            }
        }

        return -1;

        void EnqueueStartLocation()
        {
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] == Your)
                {
                    grid[i][j] = Wall; // mark start visited in-place before BFS begins
                    queue.Enqueue(i * n + j);
                    return;
                }
            }
        }
    }
}