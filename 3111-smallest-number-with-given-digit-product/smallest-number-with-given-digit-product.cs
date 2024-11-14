public class Solution
{
    public string SmallestNumber(long n)
    {
        if (n == 1)
            return "1";

        var digits = new List<int>();

        for (var i = 9; i > 1 && n != 1; i--)
        {
            while (n % i == 0)
            {
                digits.Add(i);
                n /= i;
            }
        }

        if (n >= 10)
            return "-1";

        return string.Concat(digits.Order());
    }
}