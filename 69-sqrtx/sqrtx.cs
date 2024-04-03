public class Solution
{
    public int MySqrt(int x)
    {
        long left = 0;
        long right = int.MaxValue;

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