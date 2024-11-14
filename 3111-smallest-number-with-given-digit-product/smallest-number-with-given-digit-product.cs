public class Solution
{
    public string SmallestNumber(long n)
    {
        if (n == 1)
            return "1";

        var digits = new Stack<sbyte>();

        for (sbyte i = 9; i > 1 && n > 1; i--)
        {
            while (n % i == 0)
            {
                digits.Push(i);
                n /= i;
            }
        }

        return n == 1 ? string.Concat(digits) : "-1";
    }
}