public class Solution
{
    public int NearestValidPoint(int x, int y, int[][] points) => points
        .Select((point, i) => new { x = point[0], y = point[1], i })
        .Where(p => p.x == x || p.y == y)
        .MinBy(p => Math.Abs(p.x - x) +  Math.Abs(p.y - y))?.i ?? -1;
}