public class Solution
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        var found = false;
        var row = matrix.Length - 1;
        var col = 0;

        while (row >= 0 && col < matrix[0].Length && !found)
        {
            (row, col, found) = matrix[row][col] switch
            {
                var cur when cur == target => (row, col, found: true),
                var cur when cur > target => (row - 1, col, found: false),
                var cur when cur < target => (row, col + 1, found: false),
            };
        }

        return found;
    }
}