public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    [..
        from i in Enumerable.Range(0, grid[0].Length)
        let widths =
            from row in grid
            select row[i].ToString().Length
        select widths.Max()
    ];
}