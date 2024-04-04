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
            var rest = n - full;
            var next = mid + 1;

            if (rest >= next)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left;
    }
}