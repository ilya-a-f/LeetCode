public class Solution
{
    public int ComputeArea(
        int ax1, int ay1, int ax2, int ay2,
        int bx1, int by1, int bx2, int by2)
    {
        var cx1 = Math.Max(ax1, bx1);
        var cx2 = Math.Min(ax2, bx2);
        var cy1 = Math.Max(ay1, by1);
        var cy2 = Math.Min(ay2, by2);
        var areaC = Area(cx1, cy1, cx2, cy2);
        var areaA = Area(ax1, ay1, ax2, ay2);
        var areaB = Area(bx1, by1, bx2, by2);        
        return areaA + areaB - areaC;

        int Area(int x1, int y1, int x2, int y2) =>
            Math.Max(0, x2 - x1) * Math.Max(0, y2 - y1);
    }
}