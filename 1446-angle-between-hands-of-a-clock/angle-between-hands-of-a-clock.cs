public class Solution
{
    public double AngleClock(int hour, int minutes)
    {
        var degree1 = minutes * 6.0;
        var degree2 = hour % 12 * 30.0 + minutes * 0.5;
        var angle = Math.Abs(degree1 - degree2);
        return Math.Min(angle, 360 - angle);
    }
}