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
            var digit = reader % 2 + 1;
            var count = s[reader];

            for (; count > 0 && writer < n; count--, writer++)
            {
                s[writer] = (byte)digit;
                result += 2 - digit;
            }
        }

        return result;
    }
}