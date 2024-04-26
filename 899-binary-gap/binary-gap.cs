public class Solution
{
    public int BinaryGap(int n)
    {
        int? gap = null;
        int maxGap = 0;

        while (n > 0)
        {
            if ((n & 1) != 0)
            {
                maxGap = Math.Max(maxGap, gap ?? int.MinValue);
                gap = 0;
            }

            gap += 1;
            n >>= 1;
        }

        return maxGap;
    }
}