public class Solution
{
    public long MaximumSubarraySum(int[] nums, int k)
    {
        var result = 0L;
        var current = 0L;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            dict.TryAdd(nums[i], 0);
            dict[nums[i]] += 1;
            current += nums[i];

            if (i - k >= 0)
            {
                current -= nums[i - k];

                if (--dict[nums[i - k]] == 0)
                    dict.Remove(nums[i - k]);                
            }
            
            if (i + 1 >= k && dict.Count == k)
                result = Math.Max(result, current);

        }

        return result;        
    }
}