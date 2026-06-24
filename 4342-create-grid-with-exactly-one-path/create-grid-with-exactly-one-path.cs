public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new char[m][];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            grid[row] ??= new char[n];

            if (row == 0 || col == n - 1)
                grid[row][col] = Free;
            else
                grid[row][col] = Obstacle;
        }

        return Array.ConvertAll(grid, row => new string(row));
    }
}