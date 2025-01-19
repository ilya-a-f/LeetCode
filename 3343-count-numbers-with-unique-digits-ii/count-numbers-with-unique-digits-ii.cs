public class Solution
{
    public int NumberCount(int a, int b)
    {
        var result = 0;

        for (var i = a; i <= b; i++)
        {
            if (HaveUniqueDigits(i))
                result += 1;
        }

        return result;
    }

    public bool HaveUniqueDigits(int n)
    {
        var digits = 0;

        while (n > 0)
        {
            (n, var digit) = int.DivRem(n, 10);

            if ((digits & 1 << digit) == 0)
                digits |= 1 << digit;
            else
                return false;
        }

        return true;
    }
}