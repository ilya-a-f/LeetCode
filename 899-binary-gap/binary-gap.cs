public class Solution
{
    public int BinaryGap(int n)
    {
        var curGap = int.MinValue;
        var maxGap = 0;

        while (n > 0)
        {
            if ((n & 1) != 0)
            {
                maxGap = Math.Max(curGap, maxGap);
                curGap = 0;
            }

            curGap += 1;
            n >>= 1;
        }

        return maxGap;
    }
}