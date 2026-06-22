public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digits = Math.Max(0, (int)Math.Log10(n));
        Span<byte> buffer = stackalloc byte[digits + 1];

        for (var i = digits; i >= 0; i--)
        {
            (n, var digit) = int.DivRem(n, 10);
            buffer[i] = (byte)digit;
        }

        return buffer[0] != x && buffer.Contains((byte)x);
    }
}