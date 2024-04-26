public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    [..
        from col in Enumerable.Range(0, grid[0].Length)
        let widths =
            from row in grid
            select row[col].ToString().Length
        select widths.Max()
    ];
}