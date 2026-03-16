public class Solution
{
    static readonly (int, int)[] Moves =
        [(+2, +1), (+1, +2), (-1, +2), (-2, +1),
         (-2, -1), (-1, -2), (+1, -2), (+2, -1)];

    public bool CheckValidGrid(int[][] grid)
    {
        var n = grid.Length;
        var row = 0;
        var col = 0;

        if (grid[row][col] != 0)
            return false;

        for (var i = 1; i < n * n; i++)
        {
            var found = false;

            foreach (var (dr, dc) in Moves)
            {
                if (!IsValid(row + dr, col + dc))
                    continue;
                
                if (grid[row + dr][col + dc] == i)
                {
                    row += dr;
                    col += dc;
                    found = true;
                }
            }

            if (!found)
                return false;
        }

        return true;        

        bool IsValid(int row, int col) =>
            row >= 0 && row < n &&
            col >= 0 && col < n;
    }
}