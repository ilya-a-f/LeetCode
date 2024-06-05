public class Solution
{
    public int MinSpeedOnTime(int[] dist, double hour)
    {
        var left = 1;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var res = CheckSpeed(mid);
            //Console.WriteLine($"mid={mid} res={res}");

            if (res)
                right = mid;
            else
                left = mid + 1;
        }

        return left == int.MaxValue ? -1 : left;

        bool CheckSpeed(int speed)
        {
            var time = 0L;

            foreach (var d in dist.SkipLast(1))
            {
                var dt = (1L * d + speed - 1) / speed;
                time += dt;
            }

            return time + 1d * dist[^1] / speed <= hour;
        }
    }
}