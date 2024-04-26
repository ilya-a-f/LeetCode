public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    (
        from i in Enumerable.Range(0, grid[0].Length)
        let column = from row in grid select row[i]
        let widths = from num in column select num.ToString().Length
        select widths.Max()
    ).ToArray();
}