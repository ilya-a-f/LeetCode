using System.Runtime.InteropServices;

public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var result = 0;
        var n = queries.Length;
        var balls = new Dictionary<int, int>(n);
        var colors = new Dictionary<int, int>(n);

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            if (balls.TryGetValue(x, out var c) && --colors[c] == 0)
                result -= 1;

            balls[x] = y;
            ref var color = ref CollectionsMarshal.GetValueRefOrAddDefault(colors, y, out var exists);

            if (color++ == 0)
                result += 1;

            return result;
        });
    }
}