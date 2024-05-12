public class Solution
{
    public int[] delta = [-1, 0, 1];

    public int[][] LargestLocal(int[][] grid) =>
    [..
        from row in Enumerable.Range(1, grid.Length - 2) select
        (
            from col in Enumerable.Range(1, grid[0].Length - 2) select
            (
                from i in delta
                from j in delta
                select grid[row + i][col + j]
            ).Max()
        ).ToArray()
    ];
}