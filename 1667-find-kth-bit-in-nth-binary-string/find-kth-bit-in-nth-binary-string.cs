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
                case var len when len / 2 == 1:
                    return (char)('0' + invert % 2);

                case var len when len / 2 == k:
                    return (char)('1' - invert % 2);

                case var len when len / 2 < k:
                    k = len - k;
                    invert += 1;
                    break;
            }
        }

        return '$';
    }
}