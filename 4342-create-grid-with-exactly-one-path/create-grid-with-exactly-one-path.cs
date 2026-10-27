public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new string[m];
        grid[0] = new string(Free, n);

        for (var row = 1; row < m; row++)
            grid[row] = new string(Obstacle, n - 1) + Free;

        return grid;
    }
}