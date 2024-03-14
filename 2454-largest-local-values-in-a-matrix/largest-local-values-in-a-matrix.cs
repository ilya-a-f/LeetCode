public class Solution
{
    public int[][] LargestLocal(int[][] grid)
    {
        var result =
            from i in Enumerable.Range(1, grid.Length - 2)
            let rows =
                from j in Enumerable.Range(1, grid[0].Length - 2)
                let values =
                    from di in Enumerable.Range(i - 1, 3)
                    from dj in Enumerable.Range(j - 1, 3)
                    select grid[di][dj]
                select values.Max()
            select rows.ToArray();

        return result.ToArray();
    }
}