public class Solution
{
    public record struct Rect(int x1, int y1, int x2, int y2)
    {
        public int Width => x2 - x1;
        public int Height => y2 - y1;
        public bool IsValid => Width > 0 && Height > 0;
        public int Area => IsValid ? Width * Height : 0;

        public static Rect operator& (Rect thiz, Rect that) => new
        (
            Math.Max(thiz.x1, that.x1),
            Math.Max(thiz.y1, that.y1),
            Math.Min(thiz.x2, that.x2),
            Math.Min(thiz.y2, that.y2)
        );
    }

    public int ComputeArea(
        int ax1, int ay1, int ax2, int ay2,
        int bx1, int by1, int bx2, int by2)
    {
        var aRect = new Rect(ax1, ay1, ax2, ay2);
        var bRect = new Rect(bx1, by1, bx2, by2);
        var cRect = aRect & bRect;
        return aRect.Area + bRect.Area - cRect.Area;
    }
}