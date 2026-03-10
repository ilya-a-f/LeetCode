public class Solution
{
    const int EmptyCell = 0;
    const int FreshOrange = 1;
    const int RottenOrange = 2;

    static readonly (int, int)[] Delta =
        [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int OrangesRotting(int[][] grid)
    {
        var result = 0;
        var totalFresh = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];
        var queue = new Queue<(int Row, int Col)>();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == FreshOrange)
            {
                totalFresh += 1;
            }
            
            if (grid[i][j] == RottenOrange)
            {
                queue.Enqueue((i, j));
                visited[i, j] = true;
            }
        }


        while (totalFresh > 0 && queue.Any())
        {
            result += 1;
            var count = queue.Count;

            while (count --> 0)
            {
                var (r, c) = queue.Dequeue();

                foreach (var (dr, dc) in Delta)
                {
                    var row = r + dr;
                    var col = c + dc;

                    if (row >= 0 && row < m &&
                        col >= 0 && col < n &&
                        visited[row, col] == false &&
                        grid[row][col] == FreshOrange)
                    {
                        totalFresh -= 1;
                        visited[row, col] = true;
                        queue.Enqueue((row, col));
                    }
                }                                
            }
        }

        return totalFresh > 0 ? -1 : result;
    }
}