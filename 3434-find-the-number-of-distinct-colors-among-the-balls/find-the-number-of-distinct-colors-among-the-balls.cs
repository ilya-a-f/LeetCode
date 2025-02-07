public class Solution
{
    public int[] QueryResults(int limit, int[][] queries)
    {
        var balls = new Dictionary<int, int>();
        var colors = new Dictionary<int, int>();

        return Array.ConvertAll(queries, q =>
        {
            var x = q[0];
            var y = q[1];

            if (balls.TryGetValue(x, out var color) && --colors[color] == 0)
                colors.Remove(color);            

            colors.TryAdd(y, 0);
            colors[y] += 1;
            balls[x] = y;           
            
            return colors.Count;
        });
    }
}