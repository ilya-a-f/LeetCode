public class Solution
{
    public bool IsStrictlyPalindromic(int n)
    {
        var maxDigits = (int)Math.Log2(n) + 1;
        Span<int> buffer = stackalloc int[maxDigits];

        for (var b = 2; b <= n - 2; b++)
        {
            var digits = ToBase(n, b, buffer);
            if (!IsPalindromic(buffer, digits))
                return false;
        }

        return true;

        int ToBase(int n, int @base, Span<int> buffer)
        {
            buffer.Clear();
            var digits = (int)(Math.Log2(n) / Math.Log2(@base)) + 1;
            buffer = buffer[..digits];

            for (var i = 1; i <= digits; i++)
                (buffer[^i], n) = int.DivRem(n, @base);

            return digits;
        }

        bool IsPalindromic(Span<int> buffer, int digits)
        {
            for (var i = 0; i < digits / 2; i++)
                if (buffer[i] != buffer[digits - i - 1])
                    return false;
            
            return true;
        }
    }
}