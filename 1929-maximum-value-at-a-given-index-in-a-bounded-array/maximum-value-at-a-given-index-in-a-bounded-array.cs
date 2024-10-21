public class Solution
{
    public int MaxValue(int n, int index, int maxSum)
    {
        maxSum -= n;
        var left = 0;
        var right = maxSum;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CalcSum(mid) > maxSum)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        long CalcSum(int value)
        {
            var n1 = Math.Min(value, index + 1);
            var n2 = value - Math.Max(0, value - n + index);
            return SumN(value, n1) + SumN(value, n2) - value;
        }

        long SumN(int a, int c, int d = -1)
        {
            return (2L * a + d * (c - 1)) * c / 2;
        }
    }
}