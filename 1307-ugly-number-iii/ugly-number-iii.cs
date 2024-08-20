public class Solution
{
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        var left = 1;
        var right = int.MaxValue;

        var ab  = 1L * a  * b / GCD(a, b);
        var bc  = 1L * b  * c / GCD(b, c);
        var ac  = 1L * a  * c / GCD(a, c);
        var abc = 1L * ab * c / GCD(ab, c);

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (CheckNumber(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckNumber(long num)
        {
            long p = num / a + num / b + num / c;
            p -= num / ab + num / ac + num / bc;
            p += num / abc;
            return p >= n;
        }

        long GCD(long x, long y) => y % x == 0 ? x : GCD(y % x, x);
    }
}