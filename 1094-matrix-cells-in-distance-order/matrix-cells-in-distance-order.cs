public class Solution
{
    public int[][] AllCellsDistOrder(int rows, int cols, int rCenter, int cCenter) =>
    [..
        from row in Enumerable.Range(0, rows)
        from col in Enumerable.Range(0, cols)
        orderby int.Abs(row - rCenter) + int.Abs(col - cCenter)
        select new[] { row, col }
    ];
}