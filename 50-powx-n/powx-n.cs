public class Solution
{
    public double MyPow(double x, int n)
    {
        var res = 1d;
        var y = Math.Abs(1L * n);

        while (y > 0)
        {
            if (y % 2 != 0)
                res *= x;

            x *= x;
            y /= 2;
        }

        return int.IsNegative(n) ? 1 / res : res;
    }
}