public class Solution
{
    public double AngleClock(int hour, int minutes)
    {
        var degree1 = 6d * minutes;
        var degree2 = 30d * (hour + minutes / 60d);
        var angle = Math.Abs(degree1 - degree2);
        return Math.Min(angle, 360 - angle);
    }
}