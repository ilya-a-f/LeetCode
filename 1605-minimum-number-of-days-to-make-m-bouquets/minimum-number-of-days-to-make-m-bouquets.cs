public class Solution
{
    public int MinDays(int[] bloomDay, int m, int k)
    {
        var left = 0; // bloomDay.Min();
        var right = bloomDay.Max() + 1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            //Console.WriteLine(mid);
            if (CanMake(mid))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left == bloomDay.Max() + 1 ? -1 : left;

        bool CanMake(int day)
        {
            var i = 0;
            var count = 0;
            var adjacent = 0;
            //Console.WriteLine($"day={day}");

            while (i < bloomDay.Length)
            {
                //Console.WriteLine($"i={i}");
                adjacent = bloomDay[i] <= day ? adjacent + 1 : 0;
                count += adjacent == k ? 1 : 0;
                adjacent = adjacent % k;
                i += 1;
                //Console.WriteLine($"i={i} adjacent={adjacent} count={count} {count >= m}");
            }

            return count >= m;
        }
    }
}