public class Solution
{
    public int CountCompleteSubarrays(int[] nums)
    {
        var right = 0;
        var result = 0;
        var freq = new Dictionary<int, int>();
        var distinct = nums.ToHashSet().Count;

        for (var left = 0; left < nums.Length; left += 1)
        {
            while (freq.Count < distinct && right < nums.Length)
            {
                freq.TryAdd(nums[right], 0);
                freq[nums[right]] += 1;
                right += 1;
            }

            if (freq.Count == distinct)
                result += nums.Length - right + 1;
            
            if (--freq[nums[left]] == 0)
                freq.Remove(nums[left]);
        }

        return result;
    }
}