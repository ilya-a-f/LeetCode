public class Solution
{
    public int ComputeArea(int ax1, int ay1, int ax2, int ay2, int bx1, int by1, int bx2, int by2)
    {
        var cx1 = Math.Max(ax1, bx1);
        var cx2 = Math.Min(ax2, bx2);
        var cy1 = Math.Max(ay1, by1);
        var cy2 = Math.Min(ay2, by2);

        var areaA = Area(ax1, ax2, ay1, ay2);
        var areaB = Area(bx1, bx2, by1, by2);
        var areaC = Area(cx1, cx2, cy1, cy2);
        var overlap = (cx2 - cx1) > 0 && (cy2 - cy1) > 0;

        return areaA + areaB - (overlap ? areaC : 0);

        int Area(int x1, int x2, int y1, int y2) => (x2 - x1) * (y2 - y1);
    }
}