public class Solution
{
    public int MinSpeedOnTime(int[] dist, double hour)
    {
        var left = 1;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSpeed(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left == int.MaxValue ? -1 : left;

        bool CheckSpeed(double speed)
        {
            var time = dist.Aggregate(0d, (t, d) => Math.Ceiling(t) + d / speed);

            return time <= hour;
        }
    }
}