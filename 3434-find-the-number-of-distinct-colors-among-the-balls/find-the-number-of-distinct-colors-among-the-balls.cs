public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var result = 0;
        var balls  = new Dictionary<int, int>(queries.Length);
        var colors = new Dictionary<int, int>(queries.Length);

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            colors.TryAdd(y, 0);

            if (balls.TryGetValue(x, out var color) && --colors[color] == 0)
                result -= 1;

            balls[x] = y;
            
            if (++colors[y] == 1)
                result += 1;

            return result;
        });
    }
}