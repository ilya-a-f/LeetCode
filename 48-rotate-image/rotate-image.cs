public class Solution
{
    public void Rotate(int[][] matrix)
    {
        // transpose
        for (var i = 0; i < matrix.Length; i++)
        for (var j = i; j < matrix.Length; j++)
        {
            var temp_var = matrix[i][j];
            matrix[i][j] = matrix[j][i];
            matrix[j][i] = temp_var;
        }

        // reverse each row
        foreach (var row in matrix)
            Array.Reverse(row);
    }
}