public class Solution
{
    public int ArrangeCoins(int n)
    {
        var min = 0;
        var max = int.MaxValue;

        while (min < max)
        {
            var mid = min + (max - min) / 2;
            var sum = 1L * mid * (mid + 1) / 2;

            if (n - sum > mid)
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