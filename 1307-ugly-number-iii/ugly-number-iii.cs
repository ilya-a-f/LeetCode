public class Solution
{
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        var ab  = 1L * a  * b / GCD(a,  b);
        var bc  = 1L * b  * c / GCD(b,  c);
        var ac  = 1L * a  * c / GCD(a,  c);
        var abc = 1L * ab * c / GCD(ab, c);

        var left = 1;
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

        long GCD(long x, long y)
        {
            if (x % y == 0)
                return y;
            
            return GCD(y, x % y);
        }

        bool CheckNumber(long num)
        {
            var p = 0L;
            p += num / a  + num / b  + num / c;
            p -= num / ab + num / bc + num / ac;
            p += num / abc;
            return p >= n;
        }
    }
}