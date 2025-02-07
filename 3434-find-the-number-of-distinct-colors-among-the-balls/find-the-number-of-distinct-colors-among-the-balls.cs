public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var count = 0;
        var balls = new Dictionary<int, int>(queries.Length);
        var colors = new Dictionary<int, int>(queries.Length);

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            if (balls.TryGetValue(x, out var color) && --colors[color] == 0)
                count -= 1;

            balls[x] = y;
            colors.TryAdd(y, 0);

            if (colors[y]++ == 0)
                count += 1;

            return count;
        });
    }
}