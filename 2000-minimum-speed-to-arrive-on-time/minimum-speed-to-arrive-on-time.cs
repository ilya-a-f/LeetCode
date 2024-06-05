public class Solution
{
    public int MinSpeedOnTime(int[] dist, double hour)
    {
        var left = 1;
        var right = 10_000_007;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSpeed(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left == 10_000_007 ? -1 : left;

        bool CheckSpeed(double speed)
        {
            var time = 0d;

            for (var i = 0; i < dist.Length - 1; i++)
                time += Math.Ceiling(dist[i] / speed);

            time += dist[^1] / speed;
            return time <= hour;
        }
    }
}