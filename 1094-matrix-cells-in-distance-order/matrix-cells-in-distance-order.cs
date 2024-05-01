public class Solution
{
    public int[][] AllCellsDistOrder(int rows, int cols, int rCenter, int cCenter) =>
    [..
        from i in Enumerable.Range(0, rows)
        from j in Enumerable.Range(0, cols)
        orderby Math.Abs(i - rCenter) + Math.Abs(j - cCenter)
        select new[] { i, j }
    ];
}