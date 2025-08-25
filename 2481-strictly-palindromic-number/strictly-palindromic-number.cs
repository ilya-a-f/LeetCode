public class Solution
{
    public bool IsStrictlyPalindromic(int n)
    {
        var maxDigits = int.Log2(n) + 1;
        Span<int> buffer = stackalloc int[maxDigits];

        for (var b = 2; b <= n - 2; b++)
        {
            var number = ToBase(n, b, buffer);
            if (!IsPalindromic(number))
                return false;
        }

        return true;
    }

    public Span<int> ToBase(int n, int b, Span<int> buffer)
    {
        var digits = 0;

        while (n > 0)
        {
            buffer[digits] = n % b;
            digits += 1;
            n /= b;
        }

        buffer = buffer[..digits];
        buffer.Reverse();
        return buffer;
    }

    public bool IsPalindromic(Span<int> buffer)
    {
        var len = buffer.Length;

        for (var i = 0; i < len / 2; i++)
        {
            if (buffer[i] != buffer[len - 1 - i])
                return false;
        }

        return true;
    }
}