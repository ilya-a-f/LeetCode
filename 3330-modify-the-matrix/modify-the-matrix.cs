public class Solution
{
    public int[][] ModifiedMatrix(int[][] matrix)
    {
        for (var col = 0; col < matrix[0].Length; col++)
        {
            var max = GetColumnValues(matrix, col).Max();

            for (var row = 0; row < matrix.Length; row++)
            {
                if (matrix[row][col] == -1)
                {
                    matrix[row][col] = max;
                }
            }
        }

        return matrix;        
    }

    public IEnumerable<int> GetColumnValues(int[][] matrix, int col)
    {
        for (var i = 0; i < matrix.Length; i++)
        {
            yield return matrix[i][col];
        }
    }
}