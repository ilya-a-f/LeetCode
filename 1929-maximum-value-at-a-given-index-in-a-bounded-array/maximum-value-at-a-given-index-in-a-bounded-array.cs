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
            var sumL = Sum(mid, Math.Min(mid, 1 + index));
            var sumR = Sum(mid, Math.Min(mid, n - index));

            if (sumL + sumR - mid > maxSum)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        // Sum of Arithmetic Progression
        long Sum(int first, int count, int diff = -1) =>
            (2L * first + diff * (count - 1)) * count / 2;
    }
}