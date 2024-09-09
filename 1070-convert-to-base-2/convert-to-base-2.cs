public class Solution
{
    public string BaseNeg2(int n)
    {
        string result = null;

        for (; n != 0; n /= -2)
        {
            var d = n % -2;

            if (d < 0)
            {
                n -= 2;
                d += 2;
            }

            result = d + result;
        }

        return result ?? "0";
    }
}