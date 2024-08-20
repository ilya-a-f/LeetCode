public class Solution
{
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        var ab  = 1L * a  * b / GCD(a,  b);
        var bc  = 1L * b  * c / GCD(b,  c);
        var ac  = 1L * a  * c / GCD(a,  c);
        var abc = 1L * ab * c / GCD(ab, c);

        var left = 0;
        var right = int.MaxValue;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckNumber(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        long GCD(long x, long y) =>
            x % y == 0 ? y : GCD(y, x % y);

        bool CheckNumber(long num) =>
            + num / a  + num / b  + num / c
            - num / ab - num / bc - num / ac
            + num / abc >= n;
    }
}