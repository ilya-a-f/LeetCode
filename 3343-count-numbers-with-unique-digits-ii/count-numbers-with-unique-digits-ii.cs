public class Solution
{
    public int NumberCount(int a, int b)
    {
        var result = b - a + 1;

        for (var i = a; i <= b; i++)
        {
            var digits = 0;

            for (var n = i; n > 0; n /= 10)
            {
                var digit = n % 10;

                if ((digits & 1 << digit) != 0)
                {
                    result -= 1;
                    break;
                }

                digits |= 1 << digit;
            }
        }

        return result;
    }
}