public class Solution
{
    public int[][] LargestLocal(int[][] grid)
    {
        var delta = new int[] { -1, 0, 1 };

        var result =
            from i in Enumerable.Range(1, grid.Length - 2)
            let rows =
                from j in Enumerable.Range(1, grid[0].Length - 2)
                let values =
                    from delta_i in delta
                    from delta_j in delta
                    select grid[i + delta_i][j + delta_j]
                select values.Max()
            select rows.ToArray();

        return result.ToArray();
    }
}