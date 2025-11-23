public class Solution
{
    public long RemoveZeros(long n)
    {
        var result = 0L;
        var digit = 1L;

        for (; n > 0; n /= 10)
        {
            if (n % 10 != 0)
            {
                result += n % 10 * digit;
                digit *= 10;
            }
        }

        return result;
    }
}