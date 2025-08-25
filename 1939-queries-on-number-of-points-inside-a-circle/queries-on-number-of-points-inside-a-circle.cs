public class Solution
{
    public int[] CountPoints(int[][] points, int[][] queries)
    {
        return Array.ConvertAll(queries, q => points.Count(p =>
        {
            var dx = p[0] - q[0];
            var dy = p[1] - q[1];
            return dx * dx + dy * dy <= q[2] * q[2];
        }));
    }
}