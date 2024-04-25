public class Solution
{
    public int[] EvenOddBit(int n)
    {
        var totalCount = int.PopCount(n);
        var evenCount = 0;

        while (n > 0)
        {
            evenCount += n & 1;
            n >>= 2;
        }

        return [evenCount, totalCount - evenCount];
    }
}