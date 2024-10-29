public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var curr = new bool[m];
        var prev = new bool[m];
        Array.Fill(prev, true);

        for (var col = 1; col < n; col++)
        {
            var canMove = false;

            for (var row = 0; row < m; row++)
            {
                var value  = grid[row][col];
                curr[row]  =                 prev[row    ] && value > grid[row    ][col - 1];
                curr[row] |= row - 1 >= 0 && prev[row - 1] && value > grid[row - 1][col - 1];
                curr[row] |= row + 1  < m && prev[row + 1] && value > grid[row + 1][col - 1];
                canMove   |= curr[row];
            }

            (prev, curr) = (curr, prev);

            if (!canMove)
                return col - 1;
        }

        return n - 1;
    }
}