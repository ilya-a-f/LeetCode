public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);
        return nums
            .Select((num, i) => num + nums[^(i + 1)])
            .Distinct()
            .Count();
    }
}