public class Solution
{
    public int LargestInteger(int[] nums, int k)
    {
        var freq = new Dictionary<int, int>();
        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        if (k == nums.Length)
            return nums.Max();

        int[] candidates = (k == 1) ? nums : [nums[0], nums[^1]];
        return candidates
            .Where(c => freq[c] == 1)
            .DefaultIfEmpty(-1)
            .Max();            
    }
}