public class Solution
{
    public int[] FindDiagonalOrder(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;

        var query =
            from i in Enumerable.Range(0, m)
            from j in Enumerable.Range(0, n)
            orderby i + j, (i + j) % 2 == 0 ? -i : i
            select mat[i][j];

        return query.ToArray();
    }
}