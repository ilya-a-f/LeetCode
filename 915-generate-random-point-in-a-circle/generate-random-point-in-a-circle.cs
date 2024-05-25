public class Solution(double radius, double x_center, double y_center)
{
    public double[] RandPoint()
    {
        var r = Random.Shared.NextDouble();
        var a = Random.Shared.NextDouble();
        var (sin, cos) = Math.SinCos(a * Math.PI * 2);
        var x = x_center + radius * Math.Sqrt(r) * cos;
        var y = y_center + radius * Math.Sqrt(r) * sin;
        return [x, y];
    }
}