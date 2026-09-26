public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        var sum = 0;

        foreach (var num in nums)
            sum += num;

        var result = int.MaxValue;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum -= nums[right];

            for (; sum < x && left <= right; left++)
                sum += nums[left];

            if (sum == x)
                result = Math.Min(result, nums.Length + left - right - 1);
        }

        return result == int.MaxValue ? -1 : result;
    }
}