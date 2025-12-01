public class Solution
{
    public long RemoveZeros(long n)
    {
        var res = 0L;
        var pos = 1L;

        while (n > 0)
        {
            (n, var r) = long.DivRem(n, 10);

            if (r != 0)
            {
                res += r * pos;
                pos *= 10;
            }
        }

        return res;
    }
}