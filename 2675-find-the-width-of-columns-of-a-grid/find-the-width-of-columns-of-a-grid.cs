public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    [..
        from col in Enumerable.Range(0, grid[0].Length)
        let widths = from row in grid select row[col] switch
        {
              0 => 1,
            > 0 => 1 + (int)Math.Log10(+row[col]),
            < 0 => 2 + (int)Math.Log10(-row[col]),
        }
        select widths.Max()
    ];
}