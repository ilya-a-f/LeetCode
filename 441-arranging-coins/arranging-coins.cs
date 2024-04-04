public class Solution
{
    public int ArrangeCoins(int n)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var sum = 1L * mid * (1 + mid) / 2;

            if (sum <= n)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left - 1;
    }
}