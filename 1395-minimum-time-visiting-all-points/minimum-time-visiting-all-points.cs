public class Solution
{
    public int MinTimeToVisitAllPoints(int[][] points) =>
        points.Zip(points.Skip(1)).Sum(p => Math.Max(
            Math.Abs(p.First[0] - p.Second[0]),
            Math.Abs(p.First[1] - p.Second[1])));
}