public class Solution
{
    public int[] FindDiagonalOrder(int[][] mat) =>
    [..
        from i in Enumerable.Range(0, mat.Length)
        from j in Enumerable.Range(0, mat[0].Length)
        let isEven = (i + j) % 2 == 0
        let direct = isEven ? -i : i
        orderby i + j, direct
        select mat[i][j]
    ];
}