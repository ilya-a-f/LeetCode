public class Solution
{
    public long CountSubarrays(int[] nums, int k)
    {
        var count = 0;
        var result = 0L;
        var max = nums.Max();

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            for (; count < k && right < nums.Length; right++)
                count += (nums[right] == max) ? +1 : 0;

            result += (count >= k) ? nums.Length - right + 1 : 0;
            count += (nums[left] == max) ? -1 : 0;

            if (right == nums.Length && count < k)
                break;
        }

        return result;
    }
}