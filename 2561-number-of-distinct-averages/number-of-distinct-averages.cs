public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);
        return nums
            .Take(nums.Length / 2)
            .Select((_, i) => nums[i] + nums[^(i + 1)])
            .Distinct()
            .Count();
    }
}