public class Solution
{
    public long CountCommas(long n)
    {
        var result = 0L;
        var commas = 999L;

        for (var i = 0; n > 0; i++)
        {
            var count = Math.Min(n, commas);
            result += count * i;
            commas *= 1000;
            n -= count;
        }

        return result;
    }
}