public class Solution
{
    public int[] CountPoints(int[][] points, int[][] queries) =>
        Array.ConvertAll(queries, q => points.Count(p =>
        {
            var dx = p[0] - q[0];
            var dy = p[1] - q[1];
            var rr = q[2] * q[2];
            return dx * dx + dy * dy <= rr;
        }));
}