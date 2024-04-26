public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    [..
        from i in Enumerable.Range(0, grid[0].Length)
        let widths = from row in grid select row[i] switch
        {
              0 => 1,
            > 0 => 1 + (int)Math.Log10(+row[i]),
            < 0 => 2 + (int)Math.Log10(-row[i]),
        }
        select widths.Max()
    ];
}