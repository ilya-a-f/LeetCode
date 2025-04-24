public class Solution
{
    public int CountCompleteSubarrays(int[] nums)
    {
        var result = 0;
        var count = nums.ToHashSet().Count;
        var freq = new Dictionary<int, int>(count);

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            for (; freq.Count < count && right < nums.Length; right++)
                freq[nums[right]] = freq.GetValueOrDefault(nums[right]) + 1;

            if (freq.Count == count)
                result += nums.Length - right + 1;

            if (--freq[nums[left]] == 0)
                freq.Remove(nums[left]);
        }

        return result;
    }
}