public class Solution
{
    public double LargestTriangleArea(int[][] points)
    {
        var max = 0d;

        for (var i = 0; i < points.Length; i++)
        for (var j = i + 1; j < points.Length; j++)
        for (var k = j + 1; k < points.Length; k++)
        {
            var x1 = points[i][0];
            var y1 = points[i][1];
            var x2 = points[j][0];
            var y2 = points[j][1];
            var x3 = points[k][0];
            var y3 = points[k][1];
            var area = 0.5d * Math.Abs(x1*(y2 - y3) + x2*(y3 - y1) + x3*(y1 - y2));
            max = Math.Max(area, max);
        }

        return max;
    }
}