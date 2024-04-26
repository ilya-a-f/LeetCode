public class Solution
{
    public int[] FindColumnWidth(int[][] grid) =>
    (
        from i in Enumerable.Range(0, grid[0].Length)
        let widths =
        (
            from row in grid
            select row[i] switch
            {
                  0 => 1,
                > 0 => (int)Math.Log10(+row[i]) + 1,
                < 0 => (int)Math.Log10(-row[i]) + 2,
            }
        )
        select widths.Max()
    ).ToArray();
}