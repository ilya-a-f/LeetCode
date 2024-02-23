public class Solution {
    public int DiagonalSum(int[][] mat)
    {
        var n = mat.Length;

        var result =
            from i in Enumerable.Range(0, n)
            from j in Enumerable.Range(0, n)
            where i == j || i == n - j - 1
            select mat[i][j];

        return result.Sum();
        
    }
}