public class Solution
{
    public bool SearchMatrix(int[][] matrix, int target)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        var row = m - 1;
        var col = 0;

        while (row >= 0 && col < n)
        {
            var cur = matrix[row][col];

            if (cur == target)
            {
                return true;
            }
            else if (cur > target)
            {
                row -= 1;
            }
            else // cur < target
            {
                col += 1;
            }
        }

        return false;
    }
}