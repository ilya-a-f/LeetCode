public class Solution
{
    public bool IsPerfectSquare(int num)
    {
        var left = (long)0;
        var right = (long)num;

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