public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var n = queries.Length;
        var balls = new Dictionary<int, int>(n); // ball -> color
        var colors = new Dictionary<int, int>(n); // color -> count
        var result = colors.Count;

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            // clear old color
            balls.TryGetValue(x, out var color);
            if (color != 0 && --colors[color] == 0)
                result -= 1;

            // paint new color
            colors.TryAdd(y, 0);
            if (++colors[y] == 1)
                result += 1;

            balls[x] = y;
            return result;
        });
    }
}