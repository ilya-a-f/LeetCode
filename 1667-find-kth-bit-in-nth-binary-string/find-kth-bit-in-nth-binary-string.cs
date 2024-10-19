public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var invert = 0;
        var result = 0;

        for (; n > 0; n--)
        {
            switch (n)
            {
                case 1:
                    return (char)('0' + invert % 2);

                case > 1 when 1 << (n - 1) == k:
                    return (char)('1' - invert % 2);

                case > 1 when 1 << (n - 1) < k:
                    k = (1 << n) - k;
                    invert += 1;
                    break;
            }
        }

        return '$';
    }
}