using System.Runtime.CompilerServices;

public class Solution
{
    [SkipLocalsInit]
    public int MagicalString(int n)
    {
        Span<byte> s = stackalloc byte[Math.Max(n, 3)];
        var result = 1;
        s[0] = 1;
        s[1] = 2;
        s[2] = 2;

        for (int reader = 2, writer = 3; writer < n; reader++)
        {
            var count = Math.Min(s[reader], n - writer);
            var digit = (byte)(reader % 2 + 1);
            s.Slice(writer, count).Fill(digit);
            result += count * (2 - digit);
            writer += count;
        }

        return result;
    }
}