using System.Runtime.CompilerServices;

public class Solution
{
    [SkipLocalsInit]
    public int MagicalString(int n)
    {
        var result = 1;
        Span<byte> sequence = stackalloc byte[n];
        if (0 < n) sequence[0] = 1;
        if (1 < n) sequence[1] = 2;
        if (2 < n) sequence[2] = 2;

        for (int read = 2, write = 3; write < n; read++)
        {
            byte digit = (byte)(read % 2 + 1);
            byte count = sequence[read];

            while (write < n && count --> 0)
            {
                sequence[write++] = digit;
                result += 2 - digit;
            }
        }

        return result;
    }
}