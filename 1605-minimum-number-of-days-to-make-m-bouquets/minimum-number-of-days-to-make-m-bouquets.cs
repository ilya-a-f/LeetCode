public class Solution
{
    public int MinDays(int[] bloomDay, int m, int k)
    {
        var min = bloomDay.Min();
        var max = bloomDay.Max() + 1;

        var left = min;
        var right = max + 1;

        if (1L * m * k > bloomDay.Length) return -1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CanMake(mid))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left == max + 1 ? -1 : left;

        bool CanMake(int day)
        {
            var i = 0;
            var count = 0;
            var adjacent = 0;

            while (i < bloomDay.Length)
            {
                adjacent = bloomDay[i] <= day ? adjacent + 1 : 0;
                count += adjacent == k ? 1 : 0;
                adjacent = adjacent % k;
                i += 1;

                if (count >= m)
                    break;
            }

            return count >= m;
        }
    }
}