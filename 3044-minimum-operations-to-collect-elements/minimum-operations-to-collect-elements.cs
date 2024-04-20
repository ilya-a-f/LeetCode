public class Solution
{
    HashSet<int> set = new();

    public int MinOperations(IList<int> nums, int k) =>
        Enumerable.Range(1, nums.Count)
            .Select(i => nums[^i] <= k && set.Add(nums[^i]))
            .TakeWhile(_ => set.Count < k)
            .Count() + 1;
}