public class Solution
{
    public int LargestInteger(int[] nums, int k)
    {
        var freq = new Dictionary<int, int>();
        foreach (var num in nums)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        bool numIsUnique(int num) => freq[num] == 1;

        var candidates = k switch
        {
            1 => nums.Where(numIsUnique),
            _ when k == nums.Length => nums,
            _ => new int[] { nums[0], nums[^1] }.Where(numIsUnique),
        };

        return candidates.DefaultIfEmpty(-1).Max();
    }
}