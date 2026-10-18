using System.Runtime.CompilerServices;

public class Solution
{
    [SkipLocalsInit]
    public int MagicalString(int n)
    {
        if (n <= 3)
            return 1;

        var result = 1;
        // Pack each element into a single bit instead of a full byte (8x smaller buffer)
        Span<byte> buffer = stackalloc byte[(n + 7) >> 3];
        SetBit(buffer, 0, false); // '1' -> bit 0
        SetBit(buffer, 1, true);  // '2' -> bit 1
        SetBit(buffer, 2, true);  // '2' -> bit 1

        for (int read = 2, write = 3; write < n; read++)
        {
            var digit = read % 2 + 1;
            var count = GetBit(buffer, read) ? 2 : 1; // decode count from the packed bit

            while (write < n && count-- > 0)
            {
                SetBit(buffer, write++, digit == 2); // encode digit as a single bit
                result += 2 - digit;
            }
        }

        return result;
    }

    // Helper: set/clear a single bit at the given logical index
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetBit(Span<byte> buffer, int index, bool value)
    {
        int byteIndex = index >> 3;
        int bitMask = 1 << (index & 7);
        if (value) buffer[byteIndex] |= (byte)bitMask;
        else buffer[byteIndex] &= (byte)~bitMask;
    }

    // Helper: read a single bit at the given logical index
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool GetBit(Span<byte> buffer, int index)
    {
        int byteIndex = index >> 3;
        int bitMask = 1 << (index & 7);
        return (buffer[byteIndex] & bitMask) != 0;
    }
}