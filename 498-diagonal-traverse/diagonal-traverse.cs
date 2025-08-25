public class Solution
{
    public int[] FindDiagonalOrder(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;

        var query =
            from i in Enumerable.Range(0, m)
            from j in Enumerable.Range(0, n)
            let isEven = int.IsEvenInteger(i + j)
            let direct = isEven ? -i : i
            orderby i + j, direct
            select mat[i][j];

        return query.ToArray();
    }
}