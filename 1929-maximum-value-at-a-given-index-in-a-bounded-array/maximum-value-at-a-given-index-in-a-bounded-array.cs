public class Solution
{
    public int MaxValue(int n, int index, int maxSum)
    {
        maxSum -= n;
        var left = 0;
        var right = maxSum + 10;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (GetSum(mid) <= maxSum)
                left = mid + 1;
            else
                right = mid;
        }

        return left;

        long GetSum(int value)
        {
            var cLeft = Math.Min(value, index + 1);
            var cRight = value - Math.Max(0, value + index - n);
            return ApSum(value, cLeft) + ApSum(value, cRight) - value;
        }

        // sum of arithmetic progression
        long ApSum(int a, int c, int d = -1) => (2L * a + d * (c - 1)) * c / 2;
    }
}