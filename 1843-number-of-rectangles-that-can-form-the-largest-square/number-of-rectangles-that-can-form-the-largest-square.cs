public class Solution
{
    public int CountGoodRectangles(int[][] rectangles) => rectangles
        .GroupBy(r => r.Min())
        .MaxBy(g => g.Key)
        .Count();
}