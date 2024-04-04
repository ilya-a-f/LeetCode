public class Solution
{
    public int ArrangeCoins(int n)
    {
        var left = 0;
        var right = n;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var full = 1L * mid * (mid + 1) / 2;
            var last = n - full;

            if (last < mid + 1)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}