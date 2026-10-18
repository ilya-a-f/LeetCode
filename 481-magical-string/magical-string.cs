using System.Runtime.CompilerServices;

public class Solution
{
    int[] result = Init(maxN: 100_000);

    public int MagicalString(int n) => result[n - 1];

    [SkipLocalsInit]
    static int[] Init(int maxN)
    {
        var counter = 1;
        var result = new int[maxN + 1];
        result[0] = result[1] = result[2] = 1;
        Span<byte> buffer = stackalloc byte[maxN + 1];
        stackalloc byte[] { 1, 2, 2 }.CopyTo(buffer);

        for (int read = 2, write = 3; write <= maxN; read++)
        {
            byte digit = (byte)(read % 2 + 1);
            byte count = buffer[read];

            while (write <= maxN && count --> 0)
            {
                counter += 2 - digit;
                buffer[write] = digit;
                result[write] = counter;
                write += 1;
            }
        }

        return result;
    }
}