public class Solution
{
    public int MinDays(int[] bloomDay, int m, int k)
    {
        var left = bloomDay.Min();
        var right = bloomDay.Max() + 1;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CanMakeBouquetsAtDay(day: mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left == bloomDay.Max() + 1 ? -1 : left;

        bool CanMakeBouquetsAtDay(int day)
        {
            var bouquets = 0;
            var adjacent = 0;

            foreach (var bloom in bloomDay)
            {
                if (bloom <= day)
                    adjacent += 1;
                else
                    adjacent = 0;

                if (adjacent == k)
                {
                    bouquets += 1;
                    adjacent = 0;
                }

                if (bouquets == m)
                {
                    return true;
                }
            }

            return false;
        }
    }
}