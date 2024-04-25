public class Solution
{
    public int BinaryGap(int n)
    {
        int? gap = null;
        int max = 0;

        while (n > 0)
        {
            max = (n & 1) != 0 && gap > max ? gap.Value : max;
            gap = (n & 1) != 0 ? 0 : gap;
            gap += 1;
            n >>= 1;
        }

        return max;
    }
}