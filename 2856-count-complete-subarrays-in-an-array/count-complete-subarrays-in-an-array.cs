public class Solution
{
    public int CountCompleteSubarrays(int[] nums)
    {
        var result = 0;
        var distinct = nums.ToHashSet().Count;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; left < nums.Length; left += 1)
        {
            while (freq.Count < distinct && right < nums.Length)
                freq[nums[right]] = freq.GetValueOrDefault(nums[right++]) + 1;

            if (freq.Count == distinct)
                result += nums.Length - right + 1;

            if (--freq[nums[left]] == 0)
                freq.Remove(nums[left]);
        }

        return result;
    }
}