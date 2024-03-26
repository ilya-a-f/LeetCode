public class Solution
{
    public int MinTimeToVisitAllPoints(int[][] points) =>
        Enumerable.Range(0, points.Length - 1)
            .Sum(i => Math.Max(
                Math.Abs(points[i][0] - points[i + 1][0]),
                Math.Abs(points[i][1] - points[i + 1][1])));
}