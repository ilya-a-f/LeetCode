public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = 0;
        var result = 0;

        for (; n > 0; n--)
        {
            var len = 1 << n;

            if (len - 1 == 1)
            {
                result = 0;
                break;
            }
            else if (k == len / 2)
            {
                result = 1;
                break;
            }
            else if (k > len / 2)
            {
                invert = 1 - invert;
                k = len - k;
            }
        }

        return (char)('0' + result ^ invert);
    }
}