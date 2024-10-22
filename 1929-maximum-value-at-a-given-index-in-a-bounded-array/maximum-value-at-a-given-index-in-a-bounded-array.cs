public class Solution
{
    public int MaxValue(int n, int index, int maxSum)
    {
        maxSum -= n;
        var left = 0;
        var right = maxSum;

        while (left <= right)
        {
            var value = left + (right - left) / 2;
            var sumL = Sum(value, Math.Min(value, 1 + index));
            var sumR = Sum(value, Math.Min(value, n - index));

            if (sumL + sumR - value > maxSum)
                right = value - 1;
            else
                left = value + 1;
        }

        return left;

        // Sum of Arithmetic Progression
        long Sum(int first, int count, int diff = -1) =>
            (2L * first + diff * (count - 1)) * count / 2;
    }
}