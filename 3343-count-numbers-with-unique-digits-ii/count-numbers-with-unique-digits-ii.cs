public class Solution
{
    public int NumberCount(int a, int b)
    {
        var count = 0;

        for (var n = a; n <= b; n++)
        {
            if (HaveUniqueDigits(n))
                count += 1;
        }

        return count;
    }

    public bool HaveUniqueDigits(int n)
    {
        Span<bool> digits = stackalloc bool[10];

        while (n > 0)
        {
            (n, var d) = int.DivRem(n, 10);

            if (!(digits[d] ^= true))
                return false;
        }

        return true;
    }
}