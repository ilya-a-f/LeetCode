public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var balls = new Dictionary<int, int>(); // ball -> color
        var colors = new Dictionary<int, int>(); // color -> count

        return Array.ConvertAll(queries, q =>
        {
            var ball = q[0];
            var color = q[1];

            // clear old color
            var found = balls.TryGetValue(ball, out var old);
            if (found && --colors[old] == 0)
                colors.Remove(old);

            // paint new color
            balls[ball] = color;
            colors.TryAdd(color, 0);
            colors[color] += 1;

            return colors.Count;
        });
    }
}