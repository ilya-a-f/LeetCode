public class Solution
{
    public int ArrangeCoins(int n)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var sum = 1L * mid * (mid + 1) / 2;
            var rest = n - sum;

            if (rest < mid + 1)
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