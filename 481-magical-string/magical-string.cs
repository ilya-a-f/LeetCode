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
            byte count = s[reader];

            for (; count > 0 && writer < n; count--, writer++)
            {
                byte digit = (byte)(reader % 2 + 1);
                result += 2 - digit;
                s[writer] = digit;
            }
        }

        return result;
    }
}