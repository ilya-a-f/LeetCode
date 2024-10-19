public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = 0;
        var result = 0;

        for (; n > 0; n--)
        {
            switch (1 << n)
            {
                case var len when 1 == len - 1:
                    return (char)('0' + invert % 2);

                case var len when k == len / 2:
                    return (char)('1' - invert % 2);

                case var len when k > len / 2:
                    k = len - k;
                    invert += 1;
                    break;
            }
        }

        return '$';
    }
}