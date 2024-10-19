public class Solution
{
    public char FindKthBit(int n, int k)
    {
        k -= 1;
        var invert = false;
        var result = int.MaxValue;
        var len = (1 << n) - 1;

        while (len > 0)
        {
            if (len == 1)
            {
                result = 0;
                break;
            }

            if (k == len / 2)
            {
                result = 1;
                break;
            }

            if (k > len / 2)
            {
                k = len - k - 1;
                invert = !invert;
            }

            len /= 2;
        }

        return (char)('0' + (invert ? 1 - result : result));
    }
}