public class Solution
{
    public int SmallestDivisor(int[] nums, int threshold)
    {
        var left = 1;
        var right = nums.Max();

        while (left <= right)
        {
            var div = left + (right - left) / 2;
            var sum = nums.Sum(num => (num + div - 1) / div);

            if (sum <= threshold)
                right = div - 1;
            else
                left = div + 1;
        }

        return left;
    }
}