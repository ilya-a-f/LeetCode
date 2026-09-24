public class Solution
{
    public int MinOperations(int[] nums, int x)
    {
        long sum = -x;
        var result = int.MaxValue;

        foreach (var num in nums)
            sum += num;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum -= nums[right];

            for (; sum < 0 && left <= right; left++)
                sum += nums[left];

            if (sum != 0)
                continue;

            var length = right - left + 1;
            result = Math.Min(result, nums.Length - length);
        }

        return result == int.MaxValue ? -1 : result;
    }
}