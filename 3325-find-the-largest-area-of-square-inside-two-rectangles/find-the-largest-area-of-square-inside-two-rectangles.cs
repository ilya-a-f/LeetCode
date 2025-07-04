public class Solution
{
    public record struct Rect(int a, int b, int c, int d)
    {
        public int Width => c - a;
        public int Height => d - b;
        public bool IsValid => a <= c && b <= d;
        public override string ToString() => $"[{a},{b}]-[{c},{d}]";

        public Rect Intersect(Rect that) => new Rect
        (
            Math.Max(this.a, that.a),
            Math.Max(this.b, that.b),
            Math.Min(this.c, that.c),
            Math.Min(this.d, that.d)
        );
    }

    public long LargestSquareArea(int[][] bottomLeft, int[][] topRight)
    {
        var result = 0L;
        var n = bottomLeft.Length;

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            var iRect = GetRect(i);
            var jRect = GetRect(j);
            var intersect = iRect.Intersect(jRect);
            if (intersect.IsValid)
            {
                var square = Math.Min(intersect.Width, intersect.Height);
                result = Math.Max(result, 1L * square * square);
            }
        }

        return result;

        Rect GetRect(int index)
        {
            var a = bottomLeft[index][0];
            var b = bottomLeft[index][1];
            var c = topRight[index][0];
            var d = topRight[index][1];
            var rect = new Rect(a, b, c, d);
            return rect;
        }
    }
}