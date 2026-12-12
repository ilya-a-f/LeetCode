public class Solution
{
    public int CountCornerRectangles(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var ones = new HashSet<(int, int)>();

        for (var r1 = 0; r1 < m; r1++)
        for (var c1 = 0; c1 < n; c1++)
        {
            if (grid[r1][c1] == 0)
                continue;

            foreach (var (r2, c2) in ones)
            {
                if (ones.Contains((r1, c2)) &&
                    ones.Contains((r2, c1)))
                    result += 1;
            }

            ones.Add((r1, c1));
        }

        return result;
    }
}