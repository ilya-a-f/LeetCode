public class Solution
{
    public int[][] ModifiedMatrix(int[][] matrix)
    {
        var rows = matrix.Length;
        var cols = matrix[0].Length;
        var result = new int[rows][];

        for (var col = 0; col < cols; col++)
        {
            var max = GetColumnValues(matrix, col).Max();

            for (var row = 0; row < rows; row++)
            {
                result[row] ??= new int[cols];

                if (matrix[row][col] == -1)
                {
                    result[row][col] = max;
                }
                else
                {
                    result[row][col] = matrix[row][col];
                }
            }
        }

        return result;
    }

    public IEnumerable<int> GetColumnValues(int[][] matrix, int col)
    {
        for (var row = 0; row < matrix.Length; row++)
        {
            yield return matrix[row][col];
        }
    }
}