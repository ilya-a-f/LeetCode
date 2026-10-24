public class Solution
{
    public int[] LastVisitedCell(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var (row, dr) = (0, 0);
        var (col, dc) = (0, 0);
        var visited = new bool[m, n];

        do
        {
            row += dr; col += dc;
            visited[row, col] = true;

            (dr, dc) = grid[row][col] switch
            {
                'L' => (0, -1),
                'R' => (0, +1),
                'U' => (-1, 0),
                'D' => (+1, 0),
            };
        }
        while (CanMove(row + dr, col + dc));

        return [row, col];

        bool CanMove(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n &&
            !visited[row, col];
    }
}