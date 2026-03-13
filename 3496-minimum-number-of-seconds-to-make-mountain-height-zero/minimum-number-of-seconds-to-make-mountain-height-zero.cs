public class Solution
{
    public long MinNumberOfSeconds(int mountainHeight, int[] workerTimes)
    {
        var left = 0L;
        var right = long.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (Possible(mid))
                right = mid;
            else
                left = mid + 1;

        }

        return left;

        bool Possible(long seconds)
        {
            var total = 0L;

            foreach (var time in workerTimes)
            {
                var d = 8d * seconds / time + 1;
                var x = (long)(Math.Sqrt(d) - 1) / 2;
                total += x;

                if (total >= mountainHeight)
                    return true;
            }

            return false;
        }
    }
}