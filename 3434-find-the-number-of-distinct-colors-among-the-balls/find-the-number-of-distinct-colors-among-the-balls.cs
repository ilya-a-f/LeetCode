public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var balls = new Dictionary<int, int>(); // ball -> color
        var colors = new Dictionary<int, int>(); // color -> count

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            // clear old color
            if (balls.TryGetValue(x, out var c) && --colors[c] == 0)
                colors.Remove(c);

            // paint new color
            balls[x] = y;
            colors[y] = colors.GetValueOrDefault(y) + 1;
            return colors.Count;
        });
    }
}