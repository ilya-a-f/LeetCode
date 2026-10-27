public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new string[m];
        grid[0] = new string(Free, n);

        if (m > 1)
        {
            var str = string.Create(n, n, (span, n) =>
            {
                span[..^1].Fill(Obstacle);
                span[^1] = Free;
            });

            for (var row = 1; row < m; row++)
                grid[row] = str;
        }

        return grid;
    }
}