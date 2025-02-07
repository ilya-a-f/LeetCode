public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var balls = new Dictionary<int, int>();
        var colors = new Dictionary<int, int>();
        var colorsCount = 0;

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            colors.TryAdd(y, 0);

            if (balls.TryGetValue(x, out var color) && --colors[color] == 0)
                colorsCount -= 1;
            
            if (++colors[y] == 1)
                colorsCount += 1;

            balls[x] = y;            
            return colorsCount;
        });
    }
}