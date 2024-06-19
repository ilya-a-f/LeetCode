public class Solution
{
    public int MinDays(int[] bloomDay, int m, int k)
    {
        var left = bloomDay.Min();
        var right = bloomDay.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanMakeBouquetsAtDay(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left <= bloomDay.Max() ? left : -1;

        bool CanMakeBouquetsAtDay(int day)
        {
            var bouquets = 0;
            var adjacent = 0;

            foreach (var flower in bloomDay)
            {
                adjacent = flower <= day ? adjacent + 1 : 0;
                bouquets = adjacent == k ? bouquets + 1 : bouquets;
                adjacent = adjacent == k ? 0 : adjacent;
            }

            return bouquets >= m;
        }
    }
}