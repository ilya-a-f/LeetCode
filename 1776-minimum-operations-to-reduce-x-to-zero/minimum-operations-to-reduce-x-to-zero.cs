public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        long sum = -x;

        foreach (var num in nums)
            sum += num;

        var result = int.MaxValue;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum -= nums[right];

            for (; sum < 0 && left <= right; left++)
                sum += nums[left];

            if (sum == 0)
                result = Math.Min(result, nums.Length - (right - left + 1));
        }

        return result == int.MaxValue ? -1 : result;
    }
}