public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new char[m][];
        var result = new string[m];

        for (var row = 0; row < m; row++)
        {
            grid[row] = new char[n];

            if (row == 0)
            {
                Array.Fill(grid[row], Free);
            }
            else
            {
                Array.Fill(grid[row], Obstacle, 0, n - 1);
                grid[row][n - 1] = Free;
            }

            result[row] = new string(grid[row]);
        }

        return result;
    }
}