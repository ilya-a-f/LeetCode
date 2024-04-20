public class Solution
{
    public int CountGoodRectangles(int[][] rectangles)
    {
        var squares = Array.ConvertAll(rectangles, r => r.Min());
        var maxLen = squares.Max();
        return squares.Count(r => r == maxLen);
    }
}