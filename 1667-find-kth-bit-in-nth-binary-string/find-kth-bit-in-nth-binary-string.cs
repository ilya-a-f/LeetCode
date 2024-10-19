public class Solution
{
    public char FindKthBit(int n, int k)
    {
        var len = (1 << n) - 1;

        if (len == 1)
            return '0';

        if (k - 1 == len / 2)
            return '1';
        
        if (k - 1 < len / 2)
            return FindKthBit(n - 1, k);
        
        return FindKthBit(n - 1, len - k + 1) == '0' ? '1' : '0';
    }
}