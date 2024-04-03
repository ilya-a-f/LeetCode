public class Solution
{
    public int MySqrt(int x)
    {
        var left = 0L;
        var right = x + 1L;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (mid * mid <= x)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return (int)right - 1;
    }
}