public class Solution
{
    public int MySqrt(int x)
    {
        var left = 0;
        var right = x;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (1L * mid * mid > x)
            {
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
            }
        }

        return right;
    }
}