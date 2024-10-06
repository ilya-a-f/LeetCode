public class Solution
{
    public int ConcatenatedBinary(int n)
    {
        var result = 0L;

        for (var i = 1; i <= n; i++)
        {
            result = ((result << int.Log2(i) << 1) + i) % 1_000_000_007;
        }

        return (int)result;
    }
}