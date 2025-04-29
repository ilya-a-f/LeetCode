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
            {
                if (nums[right] == max)
                    count += 1;
            }

            if (count >= k)
                result += nums.Length - right + 1;

            if (nums[left] == max)
                count -= 1;
        }

        return result;
    }
}