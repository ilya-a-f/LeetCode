public class Solution
{
    public record struct Rect(int a, int b, int c, int d)
    {
        public int Width => c - a;

        public int Height => d - b;

        public bool IsValid => Width > 0 && Height > 0;

        public override string ToString() => $"[{a},{b}]-[{c},{d}]";

        public static Rect operator& (Rect thiz, Rect that) => new
        (
            Math.Max(thiz.a, that.a),
            Math.Max(thiz.b, that.b),
            Math.Min(thiz.c, that.c),
            Math.Min(thiz.d, that.d)
        );
    }

    public long LargestSquareArea(int[][] bottomLeft, int[][] topRight)
    {
        var result = 0L;
        var n = bottomLeft.Length;

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            var iRect = CreateRect(i);
            var jRect = CreateRect(j);
            var inter = iRect & jRect;

            if (inter.IsValid)
            {
                var square = Math.Min(inter.Width, inter.Height);
                result = Math.Max(result, 1L * square * square);
            }
        }

        return result;

        Rect CreateRect(int index)
        {
            var a = bottomLeft[index][0];
            var b = bottomLeft[index][1];
            var c = topRight[index][0];
            var d = topRight[index][1];
            return new(a, b, c, d);
        }
    }
}