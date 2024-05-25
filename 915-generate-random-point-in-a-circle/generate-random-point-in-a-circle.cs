public class Solution(double radius, double x_center, double y_center)
{
    public double[] RandPoint()
    {
        var r = Random.Shared.NextDouble();
        var a = Random.Shared.NextDouble();
        var x = radius * Math.Sqrt(r) * Math.Cos(a * Math.PI * 2) + x_center;
        var y = radius * Math.Sqrt(r) * Math.Sin(a * Math.PI * 2) + y_center;
        return [x, y];
    }
}