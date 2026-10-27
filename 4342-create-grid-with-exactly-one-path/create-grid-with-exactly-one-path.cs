public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new string[m];
        Span<char> buffer = stackalloc char[n];

        for (var row = 0; row < m; row++)
        {
            buffer.Fill(row == 0 ? Free : Obstacle);
            buffer[^1] = Free;
            grid[row] = new string(buffer);
        }

        return grid;
    }
}