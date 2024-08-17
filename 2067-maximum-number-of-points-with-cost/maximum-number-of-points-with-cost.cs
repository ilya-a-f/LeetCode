public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var m = points.Length;
        var n = points[0].Length;

        var lmax = 0L;
        var rmax = 0L;
        var curr = new long[n];
        var prev = new long[n];

        for (var i = 0; i < m; i++)
        {
            (lmax, rmax) = (0L, 0L);
            (prev, curr) = (curr, prev);
            Array.Clear(curr);

            for (int l = 0; l < n; l++)
            {
                var r = n - l - 1;

                lmax = Math.Max(prev[l], --lmax);
                rmax = Math.Max(prev[r], --rmax);

                curr[l] = Math.Max(curr[l], points[i][l] + lmax);
                curr[r] = Math.Max(curr[r], points[i][r] + rmax);
            }
        }

        return curr.Max();
    }
}