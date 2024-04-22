public class Solution
{
    public double LargestTriangleArea(int[][] points)
    {
        var maxArea = 0d;

        for (var i1 =      0; i1 < points.Length; i1++)
        for (var i2 = i1 + 1; i2 < points.Length; i2++)
        for (var i3 = i2 + 1; i3 < points.Length; i3++)
        {
            var x1 = points[i1][0];
            var y1 = points[i1][1];
            var x2 = points[i2][0];
            var y2 = points[i2][1];
            var x3 = points[i3][0];
            var y3 = points[i3][1];

            var a = x1 * (y2 - y3);
            var b = x2 * (y3 - y1);
            var c = x3 * (y1 - y2);

            var area = 1d * Math.Abs(a + b + c) / 2;
            maxArea = Math.Max(area, maxArea);
        }

        return maxArea;
    }
}