public class Solution
{
    public int ArrangeCoins(int n)
    {
        var left = 0;
        var right = Math.Max(n, 10);

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var sum = 1L * mid * (mid + 1) / 2;

            if (sum > n)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return right - 1;
    }
}