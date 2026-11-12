public class Solution
{
    public int[] FindBall(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
            result[i] = Track(i);

        return result;

        int Track(int ball)
        {
            for (var j = 0; j < m; j++)
            {
                var b = grid[j][ball];
                ball += grid[j][ball];

                if (ball < 0 || ball >= n ||
                    grid[j][ball] != b)
                    return -1;
            }

            return ball;
        }
    }
}