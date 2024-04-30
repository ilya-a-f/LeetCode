public class Solution
{
    public int MinDays(int[] bloomDay, int m, int k)
    {
        if (1L * m * k > bloomDay.Length)
        {
            return -1;
        }

        var left = bloomDay.Min();
        var right = bloomDay.Max() + 1;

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

        return left;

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