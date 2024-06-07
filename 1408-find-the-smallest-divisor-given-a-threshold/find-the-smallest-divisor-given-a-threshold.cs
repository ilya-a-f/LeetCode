public class Solution
{
    public int SmallestDivisor(int[] nums, int threshold)
    {
        var left = 1;
        var right = nums.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CheckDivisor(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        bool CheckDivisor(int divisor)
        {
            var sum = 0;

            foreach (var num in nums)
                sum += (num + divisor - 1) / divisor;

            return sum <= threshold;
        }
    }
}