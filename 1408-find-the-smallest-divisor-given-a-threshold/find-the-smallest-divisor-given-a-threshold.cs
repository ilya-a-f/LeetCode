public class Solution
{
    public int SmallestDivisor(int[] nums, int threshold)
    {
        var left = 1;
        var right = nums.Max();

        while (left <= right)
        {
            var sum = 0;
            var div = left + (right - left) / 2;

            foreach (var num in nums)
                if ((sum += (num + div - 1) / div) > threshold)
                    break;

            if (sum <= threshold)
                right = div - 1;
            else
                left = div + 1;
        }

        return left;
    }
}