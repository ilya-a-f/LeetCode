public class Solution
{
    public int[][] KClosest(int[][] points, int k) => points
        .OrderBy(p => Math.Sqrt(p[0] * p[0] + p[1] * p[1]))
        .Take(k)
        .ToArray();
}