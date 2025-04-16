public class Solution
{
    public long CountGood(int[] nums, int k)
    {
        var pairs = 0L;
        var result = 0L;
        var dict = new Dictionary<int, int>();

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            while (pairs < k && right < nums.Length)
            {
                dict.TryAdd(nums[right], 0);
                pairs += dict[nums[right]];
                dict[nums[right]] += 1;
                right += 1;
            }

            if (pairs >= k)
                result += nums.Length - right + 1;

            dict[nums[left]] -= 1;
            pairs -= dict[nums[left]];
        }

        return result;
    }
}