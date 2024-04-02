public class Solution
{
    public bool IsPerfectSquare(int num)
    {
        long left = 0;
        long right = num;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (mid * mid < num)
            {
                left = mid + 1;
            }
            else
            {
                right = mid;
            }
        }

        return left * left == num;
    }
}