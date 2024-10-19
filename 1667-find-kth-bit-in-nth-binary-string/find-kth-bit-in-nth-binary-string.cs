public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = false;
        var result = int.MaxValue;
        k -= 1;

        for (; n != 0; n -= 1)
        {
            var len = (1 << n) - 1;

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
        }

        return (char)('0' + (invert ? 1 - result : result));
    }
}