public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0L;

        foreach (var num in nums)
            sum += num;

        if (sum < x)
            return -1;
        
        if (sum == x)
            return nums.Length;

        var maxLength = int.MinValue;
        var target = sum - x;
        sum = 0;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum > target && left < nums.Length)
                sum -= nums[left++];

            if (sum == target)
                maxLength = Math.Max(right - left + 1, maxLength);
        }

        if (maxLength == int.MinValue)
            return -1;

        return nums.Length - maxLength;
    }
}