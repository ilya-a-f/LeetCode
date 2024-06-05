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

        bool CheckSpeed(int speed)
        {
            var time = 0L;

            for (var i = 0; i < dist.Length - 1; i++)
            {
                time += (1L * dist[i] + speed - 1) / speed;
            }

            return time + 1d * dist[^1] / speed <= hour;
        }
    }
}