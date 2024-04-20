public class Solution
{
    public int CountGoodRectangles(int[][] rectangles)
    {
        var maxLen = rectangles.Max(r => r.Min());
        return rectangles.Count(r => r[0] >= maxLen && r[1] >= maxLen);
    }
}