public class Solution
{
    public int BinaryGap(int n)
    {
        var maxGap = 0;
        var curGap = int.MinValue;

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