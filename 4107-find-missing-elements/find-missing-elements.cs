public class Solution
{
    public IList<int> FindMissingElements(int[] nums) =>
        Enumerable.Range(nums.Min(), nums.Max() - nums.Min()).Except(nums).ToList();
}