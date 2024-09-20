public class Solution
{
    public int NumberCount(int a, int b)
    {
        var result = b - a + 1;

        for (var i = a; i <= b; i++)
        {
            var mask = 0;

            for (var n = i; n > 0; n /= 10)
            {
                if ((mask & 1 << n % 10) != 0)
                {
                    result -= 1;
                    break;
                }

                mask |= 1 << n % 10;
            }
        }

        return result;
    }
}