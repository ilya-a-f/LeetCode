public class Solution
{
    public int NumberOfSubmatrices(char[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var matX = new int[m, n];
        var matY = new int[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            matX[i, j] = grid[i][j] == 'X' ? 1 : 0;
            matY[i, j] = grid[i][j] == 'Y' ? 1 : 0;        
            matX[i, j] += i > 0 ? matX[i - 1, j] : 0;
            matY[i, j] += i > 0 ? matY[i - 1, j] : 0;
            matX[i, j] += j > 0 ? matX[i, j - 1] : 0;
            matY[i, j] += j > 0 ? matY[i, j - 1] : 0;
            matX[i, j] -= i > 0 && j > 0 ? matX[i - 1, j - 1] : 0;
            matY[i, j] -= i > 0 && j > 0 ? matY[i - 1, j - 1] : 0;

            if (matX[i, j] > 0 && matX[i, j] == matY[i, j])
            {
                result += 1;
            }
        }

        return result;
    }
}