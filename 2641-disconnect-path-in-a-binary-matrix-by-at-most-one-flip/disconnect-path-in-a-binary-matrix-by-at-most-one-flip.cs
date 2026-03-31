public class Solution
{
    public bool IsPossibleToCutPath(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        if (m == 1 || n == 1)
            return m > 2 || n > 2;

        var visited = new bool[m, n];

        return !FindPath(1, 0, m - 1, n - 2)
            || !FindPath(0, 1, m - 2, n - 1);

        bool FindPath(int row, int col, int targetRow, int targetCol)
        {
            if (row < 0 || row >= m ||
                col < 0 || col >= n ||
                grid[row][col] == 0 ||
                visited[row, col])
                return false;

            visited[row, col] = true;
            
            if (row == targetRow && col == targetCol)
                return true;
            
            if (FindPath(row + 1, col, targetRow, targetCol) ||
                FindPath(row, col + 1, targetRow, targetCol))
                return true;
            
            return false;
        }        
    }
}