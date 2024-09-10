public class Solution
{
    public string BaseNeg2(int n) => BaseAny(n, radix: -2);

    public string BaseAny(int n, int radix)
    {
        string result = null;

        for (; n != 0; n /= radix)
        {
            var d = n % radix;

            if (d < 0)
            {
                n -= Math.Abs(radix);
                d += Math.Abs(radix);
            }

            var c = d < 10 ? d + '0' : d + 'a' - 10;
            result = (char)c + result;
        }

        return result ?? "0";
    }
}