public class Solution
{
    public int ArrangeCoins(int n)
    {
        var min = 0;
        var max = n;

        while (min < max)
        {
            var mid = min + (max - min) / 2;
            var full = 1L * mid * (mid + 1) / 2;

            if (n - full > mid)
            {
                min = mid + 1;
            }
            else
            {
                max = mid;
            }
        }

        return min;
    }
}