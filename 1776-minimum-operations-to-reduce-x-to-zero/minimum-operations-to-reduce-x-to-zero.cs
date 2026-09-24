public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        long sum = -x;
        var maxLength = int.MinValue;

        foreach (var num in nums)
            sum += num;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum -= nums[right];

            while (sum < 0 && left <= right)
                sum += nums[left++];

            if (sum == 0)
                maxLength = Math.Max(right - left + 1, maxLength);
        }

        return maxLength >= 0 ? nums.Length - maxLength : -1;
    }
}