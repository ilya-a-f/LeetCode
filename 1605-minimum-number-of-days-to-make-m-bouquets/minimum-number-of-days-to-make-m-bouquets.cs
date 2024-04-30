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

            if (CanMakeBouquetsAtDay(day: mid))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;

        bool CanMakeBouquetsAtDay(int day)
        {
            var bouquets = 0;
            var adjacent = 0;

            foreach (var bloom in bloomDay)
            {
                adjacent = bloom <= day ? adjacent + 1 : 0;
                bouquets = adjacent == k ? bouquets + 1 : bouquets;
                adjacent = adjacent == k ? 0 : adjacent;

                if (bouquets == m)
                    return true;
            }

            return false;
        }
    }
}