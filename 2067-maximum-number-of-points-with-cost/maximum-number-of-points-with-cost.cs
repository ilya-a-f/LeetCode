public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var result = 0L;
        var m = points.Length;
        var n = points[0].Length;
        var (lmax, rmax) = (0L, 0L);
        var curr = new long[n];
        var prev = new long[n];

        for (var i = 0; i < m; i++)
        {
            (lmax, rmax) = (0L, 0L);
            (prev, curr) = (curr, prev);
            Array.Clear(curr);

            for (int l = 0, r = n - 1; l < n; l++, r--)
            {
                lmax = Math.Max(prev[l], --lmax);
                rmax = Math.Max(prev[r], --rmax);

                curr[l] = Math.Max(curr[l], points[i][l] + lmax);
                curr[r] = Math.Max(curr[r], points[i][r] + rmax);

                result = Math.Max(result, curr[l]);
                result = Math.Max(result, curr[r]);
            }
        }

        //foreach (var val in curr)
            //result = Math.Max(result, val);

        return result;
    }
}