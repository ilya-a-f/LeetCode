public class Solution
{
    public string BaseNeg2(int n)
    {
        string result = null;

        while (n != 0)
        {
            if (n % -2 is int d && d < 0)
            {
                n -= 1;
                d += 2;
            }

            result = d + result;
            n /= -2;
        }

        return result ?? "0";
    }
}