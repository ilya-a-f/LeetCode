public class NumMatrix
{
    int[][] sums;

    public NumMatrix(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        sums = Enumerable.Range(0, m)
            .Select(_ => new int[n])
            .ToArray();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            sums[i][j] = matrix[i][j];
            sums[i][j] += i > 0 ? sums[i - 1][j] : 0;
            sums[i][j] += j > 0 ? sums[i][j - 1] : 0;
            sums[i][j] -= i > 0 && j > 0 ? sums[i - 1][j - 1] : 0;
        }

        //for (var i = 0; i < m; i++)
          //  Console.WriteLine(string.Join(",", sums[i].Select(n => $"{n:D4}")));
    }
    
    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var result = sums[row2][col2];
        result -= row1 > 0 ? sums[row1 - 1][col2] : 0;
        result -= col1 > 0 ? sums[row2][col1 - 1] : 0;
        result += row1 > 0 && col1 > 0 ? sums[row1 - 1][col1 - 1] : 0;
        return result;
    }
}