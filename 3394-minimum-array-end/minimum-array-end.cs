public class Solution
{
    public long MinEnd(int n, int x)
    {
        n -= 1;
        long result = x;

        for (var i = 0; i < sizeof(long) * 8; i++)
        {
            if ((result & 1L << i) == 0)
            {
                result |= (n & 1L) << i;
                n >>>= 1;
            }
        }

        return result;
    }
}