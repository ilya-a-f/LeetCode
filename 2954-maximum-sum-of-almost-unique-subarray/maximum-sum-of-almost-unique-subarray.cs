public class Solution
{
    public long MaxSum(IList<int> nums, int m, int k)
    {
        var freq = new Dictionary<int, int>(k);
        var count = 0L;
        var result = 0L;
        var current = 0L;

        for (var i = 0; i < nums.Count; i++)
        {
            current += nums.ElementAt(i);
            current -= nums.ElementAtOrDefault(i - k);

            freq.TryAdd(nums[i], 0);

            if (freq[nums[i]]++ == 0)
                count += 1;

            if (i - k >= 0 && --freq[nums[i - k]] == 0)
                count -= 1;

            if (i + 1 >= k && count >= m && result < current)
                result = current;
        }

        return result;        
    }
}