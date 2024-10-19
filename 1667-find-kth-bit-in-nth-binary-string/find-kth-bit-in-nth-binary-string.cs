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
                case 2:
                    return (char)('0' + (invert & 1));
                
                case var len when len == k * 2:
                    return (char)('1' - (invert & 1));

                case var len when len < k * 2:
                    invert += 1;
                    k = len - k;
                    break;
            }
        }

        return '$';
    }
}