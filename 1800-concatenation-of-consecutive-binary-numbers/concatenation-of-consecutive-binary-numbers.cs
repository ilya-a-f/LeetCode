public class Solution
{
    public int ConcatenatedBinary(int n)
    {
        var result = 0L;

        for (var i = 1; i <= n; i++)
        {
            var m = int.Log2(i) + 1;
            result = result << m | i;
            result %= 1_000_000_007;
        }

        return (int)result;
    }
}