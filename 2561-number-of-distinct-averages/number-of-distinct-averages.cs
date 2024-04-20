public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);
        return Enumerable.Range(0, nums.Length / 2)
            .Select(i => nums[i] + nums[^(i + 1)])
            .Distinct()
            .Count();
    }
}