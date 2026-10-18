using System.Runtime.CompilerServices;

public class Solution
{
    [SkipLocalsInit]
    public int MagicalString(int n)
    {
        if (n <= 3)
            return 1;

        var result = 1;
        Span<byte> buffer = stackalloc byte[n];
        stackalloc byte[] { 1, 2, 2 }.CopyTo(buffer);

        for (int read = 2, write = 3; write < n; read++)
        {
            byte digit = (byte)(read % 2 + 1);
            byte count = buffer[read];

            while (write < n && count --> 0)
            {
                buffer[write++] = digit;
                result += 2 - digit;
            }
        }

        return result;
    }
}