public class Solution
{
    public long MaximumSubarraySum(int[] nums, int k)
    {
        var count = 0;
        var result = 0L;
        var current = 0L;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            dict.TryAdd(nums[i], 0);
            current += nums[i];

            if (dict[nums[i]]++ == 0)
                count += 1;

            if (i - k >= 0)
            {
                current -= nums[i - k];

                if (--dict[nums[i - k]] == 0)
                    count -= 1;
            }
            
            if (i + 1 >= k && count == k)
                result = Math.Max(result, current);

        }

        return result;        
    }
}