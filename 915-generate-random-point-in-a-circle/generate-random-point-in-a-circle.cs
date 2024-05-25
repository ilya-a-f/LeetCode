public class Solution(double radius, double x_center, double y_center)
{
    public double[] RandPoint()
    {
        var r = radius * Math.Sqrt(Random.Shared.NextDouble());
        var a = Random.Shared.NextDouble() * Math.PI * 2;
        var (sin, cos) = Math.SinCos(a);
        return [r * cos + x_center, r * sin + y_center];
    }
}