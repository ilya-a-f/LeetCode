public class Solution
{
    static readonly long[] commas = new[]
    {
        999L,
        999_000L,
        999_000_000L,
        999_000_000_000L,
        999_000_000_000_000L,
        999_000_000_000_000_000L
    };

    public long CountCommas(long n)
    {
        var result = 0L;

        for (var i = 0; i < commas.Length; i++)
        {
            var count = Math.Min(n, commas[i]);
            result += count * i;
            n -= count;
        }

        return result;
    }
}