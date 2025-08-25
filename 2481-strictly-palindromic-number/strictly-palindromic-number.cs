public class Solution
{
    public bool IsStrictlyPalindromic(int n)
    {
        var maxDigits = (int)Math.Log2(n) + 1;
        Span<int> buffer = stackalloc int[maxDigits];

        for (var b = 2; b <= n - 2; b++)
        {
            var inBase = ToBase(n, b, buffer);
            if (!IsPalindromic(inBase))
                return false;
        }

        return true;
    }

    public Span<int> ToBase(int n, int b, Span<int> buffer)
    {
        var digits = (int)(Math.Log2(n) / Math.Log2(b)) + 1;

        for (var i = digits - 1; i >= 0; i--)
            (n, buffer[i]) = int.DivRem(n, b);

        return buffer[..digits];
    }

    public bool IsPalindromic(Span<int> buffer)
    {
        var len = buffer.Length;

        for (var i = 0; i < len / 2; i++)
            if (buffer[i] != buffer[len - i - 1])
                return false;

        return true;
    }
}