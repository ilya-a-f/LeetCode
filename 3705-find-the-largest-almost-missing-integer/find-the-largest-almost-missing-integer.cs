public class Solution
{
    public int LargestInteger(int[] nums, int k)
    {
        var unique = new Dictionary<int, bool>();

        foreach (var num in nums)
            unique[num] = !unique.ContainsKey(num);

        var candidates = k switch
        {
            _ when k == nums.Length => nums,
            _ when k == 1 => nums.Where(unique.GetValueOrDefault),
            _ => new int[] { nums[0], nums[^1] }.Where(unique.GetValueOrDefault),
        };

        return candidates.DefaultIfEmpty(-1).Max();
    }
}