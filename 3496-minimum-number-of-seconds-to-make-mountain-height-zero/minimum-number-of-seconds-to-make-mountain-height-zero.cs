public class Solution
{
    public long MinNumberOfSeconds(int mountainHeight, int[] workerTimes)
    {
        var left = 0L;
        var right = (long)workerTimes.Min() * mountainHeight * (mountainHeight + 1) / 2;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (!CheckPossible(mid))
                left = mid + 1;
            else
                right = mid;
        }

        return left;

        bool CheckPossible(long seconds)
        {
            var reduce = 0L;

            foreach (var time in workerTimes)
            {
                var d = 8d * seconds / time + 1;
                reduce += (long)(Math.Sqrt(d) - 1) / 2;

                if (reduce >= mountainHeight)
                    return true;
            }

            return false;
        }
    }
}