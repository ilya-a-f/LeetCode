public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var digits = Math.Max(0, (int)Math.Log10(n));
        Span<int> buffer = stackalloc int[digits + 1];

        for (var i = digits; i >= 0; i--)
            (n, buffer[i]) = int.DivRem(n, 10);

        return buffer.Contains(x) && buffer[0] != x;
    }
}