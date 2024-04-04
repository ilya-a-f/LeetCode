public class Solution
{
    public int MySqrt(int x)
    {
        long left = 0;
        long right = x;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (mid * mid <= x)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return (int)left - 1;
    }
}