public class Solution
{
    public int NearestValidPoint(int x, int y, int[][] points) =>
        Enumerable.Range(0, points.Length)
            .Where(i => points[i][0] == x || points[i][1] == y)
            .OrderBy(i => Math.Abs(points[i][0] - x) +  Math.Abs(points[i][1] - y))
            .FirstOrDefault(-1);
    
}