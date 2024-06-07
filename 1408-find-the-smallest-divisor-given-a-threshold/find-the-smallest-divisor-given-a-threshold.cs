public class Solution
{
    public int SmallestDivisor(int[] nums, int threshold)
    {
        var left = 1;
        var right = nums.Max();

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var sum = nums.Sum(num => (num + mid - 1) / mid);

            if (sum <= threshold)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}