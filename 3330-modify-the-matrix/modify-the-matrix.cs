public class Solution
{
    public int[][] ModifiedMatrix(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var answer = new int[m][];

        for (var col = 0; col < n; col++)
        {
            var max = GetColumnValues(matrix, col).Max();

            for (var row = 0; row < m; row++)
            {
                var curr = matrix[row][col];
                answer[row] ??= new int[n];
                answer[row][col] = curr == -1 ? max : curr;
            }
        }

        return answer;
    }

    public IEnumerable<int> GetColumnValues(int[][] matrix, int col)
    {
        for (var row = 0; row < matrix.Length; row++)
        {
            yield return matrix[row][col];
        }
    }
}