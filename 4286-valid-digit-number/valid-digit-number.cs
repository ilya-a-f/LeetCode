public class Solution
{
    public bool ValidDigit(int n, int x)
    {
        var places = Math.Max(0, (int)Math.Log10(n));
        Span<int> digits = stackalloc int[places + 1];

        for (var i = places; i >= 0; i--)
            (n, digits[i]) = int.DivRem(n, 10);

        return digits.Contains(x) && digits[0] != x;
    }
}