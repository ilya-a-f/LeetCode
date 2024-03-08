public class Solution
{
    public int NearestValidPoint(int x, int y, int[][] points) => points
        .Select((point, index) => new { x = point[0], y = point[1], index })
        .Where(p => p.x == x || p.y == y)
        .MinBy(p => Math.Abs(p.x - x) + Math.Abs(p.y - y))?.index ?? -1;
}