public class Solution
{
    public int MinFallingPathSum(int[][] matrix)
    {
        var n = matrix.Length;
        var prev = new int[n];
        var curr = new int[n];               

        for (var i = 0; i < n; i++)
        {
            (prev, curr) = (curr, prev);
            Array.Fill(curr, int.MaxValue);

            for (var j = 0; j < n; j++)
            {
                curr[j] = matrix[i][j] + prev[j];

                if (j - 1 >= 0)
                    curr[j] = Math.Min(curr[j], matrix[i][j] + prev[j - 1]);
                
                if (j + 1 < n)
                    curr[j] = Math.Min(curr[j], matrix[i][j] + prev[j + 1]);
            }
        }

        return curr.Min();
    }
}