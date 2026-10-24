public class Solution
{
    public int[] LastVisitedCell(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var (row, col) = (0, 0);
        var visited = new bool[m, n];

        while (true)
        {
            visited[row, col] = true;
            var (dr, dc) = NextMove(row, col);

            if (!IsValid(row + dr, col + dc))
                break;
            
            row += dr;
            col += dc;
        }

        return [row, col];

        (int, int) NextMove(int row, int col) => grid[row][col] switch
        {
            'L' => (0, -1),
            'R' => (0, +1),
            'U' => (-1, 0),
            'D' => (+1, 0),
        };

        bool IsValid(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n &&
            !visited[row, col];
    }
}