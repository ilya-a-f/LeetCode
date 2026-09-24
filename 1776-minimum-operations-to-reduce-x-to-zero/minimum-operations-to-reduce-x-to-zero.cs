public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        long sum = -x;
        var maxLength = -1;

        foreach (var num in nums)
            sum += num;

        if (sum < 0)
            return -1;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum -= nums[right];

            while (sum < 0)
                sum += nums[left++];

            if (sum == 0)
                maxLength = Math.Max(right - left + 1, maxLength);
        }

        if (maxLength == -1)
            return -1;

        return nums.Length - maxLength;
    }
}