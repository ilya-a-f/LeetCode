public class Solution
{
    public bool CheckXMatrix(int[][] grid)
    {
        var n = grid.Length;

        var result =
            from i in Enumerable.Range(0, n)
            from j in Enumerable.Range(0, n)
            let elem = grid[i][j]
            let isDiag = i == j || i == n - j - 1
            select isDiag ? elem != 0 : elem == 0;

        return result.All(r => r);
    }
}