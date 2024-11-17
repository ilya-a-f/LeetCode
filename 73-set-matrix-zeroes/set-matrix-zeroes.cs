public class Solution 
{
    public void SetZeroes(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        var firstRowHas0 = false;
        var firstColHas0 = false;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            firstRowHas0 |= i == 0 && matrix[i][j] == 0;
            firstColHas0 |= j == 0 && matrix[i][j] == 0;

            if (matrix[i][j] == 0)
            {
                matrix[0][j] = 0;
                matrix[i][0] = 0;
            }
        }

        //foreach (var row in matrix)
          //  Console.WriteLine(string.Join(" ", row));

        for (var i = m - 1; i >= 0; i--)
        for (var j = n - 1; j >= 0; j--)
        {
            var setZero = false;
            setZero |= i == 0 && firstRowHas0;            
            setZero |= j == 0 && firstColHas0;
            setZero |= i != 0 && matrix[i][0] == 0;
            setZero |= j != 0 && matrix[0][j] == 0;

            if (setZero)
                matrix[i][j] = 0;
        }
    }
}