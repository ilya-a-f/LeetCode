public class Solution
{
    public int MinTimeToVisitAllPoints(int[][] points) =>
    (
        from i in Enumerable.Range(0, points.Length - 1)
        let start = points[i]
        let end = points[i + 1]
        let distanceX = Math.Abs(start[0] - end[0])
        let distanceY = Math.Abs(start[1] - end[1])
        select Math.Max(distanceX, distanceY)
    ).Sum();
}