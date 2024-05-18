public class Solution
{
    public bool IsToeplitzMatrix(int[][] matrix)
    {
        for (var i = 1; i < matrix.Length; i++)
        for (var j = 1; j < matrix[0].Length; j++)
            if (matrix[i][j] != matrix[i - 1][j - 1])
                return false;

        return true;
    }
}