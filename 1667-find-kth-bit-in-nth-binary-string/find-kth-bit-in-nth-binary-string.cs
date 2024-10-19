public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = 0;
        var result = 0;

        for (var len = (1 << n) - 1; len > 0; len /= 2)
        {
            if (len == 1)
            {
                result = 0;
                break;
            }
            else if (k == len / 2 + 1)
            {
                result = 1;
                break;
            }
            else if (k > len / 2 + 1)
            {
                invert = 1 - invert;
                k = len - k + 1;
            }
        }

        return (char)('0' + result ^ invert);
    }
}