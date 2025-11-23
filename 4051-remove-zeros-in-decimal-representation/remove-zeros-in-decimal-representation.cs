public class Solution
{
    public long RemoveZeros(long n)
    {
        var result = 0L;
        var digit = 1L;

        while (n > 0)
        {
            (n, var r) = long.DivRem(n, 10);
            if (r != 0)
            {
                result += r * digit;
                digit *= 10;
            }
        }

        return result;
    }
}