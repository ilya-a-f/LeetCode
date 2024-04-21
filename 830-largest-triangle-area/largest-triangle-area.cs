public class Solution
{
    public double LargestTriangleArea(int[][] points) =>
    (
        from i1 in Enumerable.Range(0, points.Length)
        from i2 in Enumerable.Range(0, points.Length)
        from i3 in Enumerable.Range(0, points.Length)
        let x1 = points[i1][0]
        let y1 = points[i1][1]
        let x2 = points[i2][0]
        let y2 = points[i2][1]
        let x3 = points[i3][0]
        let y3 = points[i3][1]
        let area = 0.5d * Math.Abs(x1*(y2 - y3) + x2*(y3 - y1) + x3*(y1 - y2))
        select area
    ).Max();
}