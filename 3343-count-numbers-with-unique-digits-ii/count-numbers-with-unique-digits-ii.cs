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
            (n, var digit) = int.DivRem(n, 10);

            if (digits[digit] == false)
                digits[digit] = true;
            else
                return false;
        }

        return true;
    }
}