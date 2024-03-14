public class Solution
{
    public int[][] LargestLocal(int[][] grid)
    {
        var result =
            from i in Enumerable.Range(1, grid.Length - 2)
            let rows =
                from j in Enumerable.Range(1, grid[0].Length - 2)
                let values =
                    from r in Enumerable.Range(i - 1, 3)
                    from c in Enumerable.Range(j - 1, 3)
                    select grid[r][c]
                select values.Max()
            select rows.ToArray();

        return result.ToArray();
    }
}