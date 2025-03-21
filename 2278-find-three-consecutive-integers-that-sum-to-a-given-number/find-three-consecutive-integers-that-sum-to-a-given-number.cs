public class Solution
{
    public long[] SumOfThree(long num)
    {
        var left = -10L;
        var right = num;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (Check(mid))
                right = mid;
            else
                left = mid + 1;
        }

        var result = new long[] { left, left + 1, left + 2 };
        return result.Sum() == num ? result : [];

        bool Check(long mid) => (mid) + (mid + 1) + (mid + 2) >= num;
    }
}