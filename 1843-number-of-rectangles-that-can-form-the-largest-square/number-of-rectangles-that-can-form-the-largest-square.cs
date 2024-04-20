public class Solution
{
    public int CountGoodRectangles(int[][] rectangles)
    {
        var maxLen = rectangles.Max(r => Math.Min(r[0], r[1]));
        return rectangles.Count(r => r[0] >= maxLen && r[1] >= maxLen);
    }
}