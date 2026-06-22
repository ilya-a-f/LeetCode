public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digits = (int)Math.Log10(n | 1) + 1;
        Span<int> buffer = stackalloc int[digits];

        for (var i = digits - 1; i >= 0; i--)
        {
            (n, var digit) = int.DivRem(n, 10);
            buffer[i] = digit;
        }

        return buffer[0] != x && buffer.Contains(x);
    }
}