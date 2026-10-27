public class Solution
{
    const char Free = '.';
    const char Obstacle = '#';

    public string[] CreateGrid(int m, int n)
    {
        var grid = new string[m];
        Span<char> buffer = stackalloc char[n];
        buffer.Fill(Free);
        grid[0] = new string(buffer);

        if (m > 1)
        {

            buffer.Fill(Obstacle);
            buffer[n - 1] = Free;
            var str = new string(buffer);

            for (var row = 1; row < m; row++)
                grid[row] = str;
        }

        return grid;
    }
}