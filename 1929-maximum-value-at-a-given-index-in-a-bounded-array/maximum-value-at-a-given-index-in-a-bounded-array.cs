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

            if (GetSum(mid) > maxSum)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        long GetSum(int value)
        {
            var sum = 0L;
            sum += SumOfAP(value, Math.Min(value, 1 + index)); // of left
            sum += SumOfAP(value, Math.Min(value, n - index)); // of right
            return sum - value;

            // Sum of Arithmetic Progression
            long SumOfAP(int a, int c, int d = -1) =>
                (2L * a + d * (c - 1)) * c / 2;
        }
    }
}