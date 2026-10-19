using System.Runtime.CompilerServices;

public class Solution
{
    [SkipLocalsInit]
    public int MagicalString(int n)
    {
        var result = 1;
        var len = Math.Max(n, 3);
        Span<byte> sequence = stackalloc byte[len];
        sequence[1] = sequence[2] = 2;
        sequence[0] = 1;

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