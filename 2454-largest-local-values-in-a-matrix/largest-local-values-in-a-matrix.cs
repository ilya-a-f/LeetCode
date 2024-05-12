public class Solution
{
    public int[][] LargestLocal(int[][] grid) =>
    [..
        from row in Enumerable.Range(1, grid.Length - 2) select
        (
            from col in Enumerable.Range(1, grid[0].Length - 2) select
            (
                from i in Enumerable.Range(-1, 3)
                from j in Enumerable.Range(-1, 3)
                select grid[row + i][col + j]
            ).Max()
        ).ToArray()
    ];
}