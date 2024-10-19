public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = 0;
        var result = 0;

        for (; n > 0; n--)
        {
            switch ((1 << n) - 1)
            {
                case 1:
                    return (char)('0' + invert % 2);

                case var len when k == len / 2 + 1:
                    return (char)('1' - invert % 2);

                case var len when k > len / 2 + 1:
                    k = len - k + 1;
                    invert += 1;
                    break;
            }
        }

        return '$';
    }
}