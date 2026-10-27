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
            Span<char> buffer = stackalloc char[n];
            buffer[..^1].Fill(Obstacle);
            buffer[^1] = Free;
            var str = new string(buffer);

            for (var row = 1; row < m; row++)
                grid[row] = str;
        }

        return grid;
    }
}