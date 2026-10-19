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
            var digit = int.IsEvenInteger(reader) ? 1 : 2;
            var count = s[reader];

            while (count > 0 && writer < n)
            {
                if (digit == 1) result += 1;
                s[writer++] = (byte)digit;
                count -= 1;
            }
        }

        return result;
    }
}