public class Solution
{
    public int DiagonalSum(int[][] mat)
    {
        var result =
            from i in Enumerable.Range(0, mat.Length)
            from j in Enumerable.Range(0, mat.Length)
            where i == j || j == mat.Length - i - 1
            select mat[i][j];

        return result.Sum();
    }
}