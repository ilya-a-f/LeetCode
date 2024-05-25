public class Solution(double radius, double x_center, double y_center)
{
    public double[] RandPoint()
    {
        var r = Random.Shared.NextDouble();
        var a = Random.Shared.NextDouble();
        var x = x_center + radius * Math.Sqrt(r) * Math.Cos(a * Math.PI * 2);
        var y = y_center + radius * Math.Sqrt(r) * Math.Sin(a * Math.PI * 2);
        return [x, y];
    }
}