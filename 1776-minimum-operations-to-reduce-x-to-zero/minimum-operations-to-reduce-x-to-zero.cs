public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0L;
        var left = 0;
        var maxLength = int.MinValue;
        var y = nums.Sum(num => 1L * num) - x;
        if (y < 0)
            return -1;

        for (var right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum > y && left < nums.Length)
                sum -= nums[left++];

            if (sum == y)
                maxLength = Math.Max(right - left + 1, maxLength);
        }

        if (maxLength == int.MinValue)
            return -1;

        return nums.Length - maxLength;
    }
}