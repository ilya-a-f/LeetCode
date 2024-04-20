public class Solution
{
    public int DistinctAverages(int[] nums)
    {
        Array.Sort(nums);
        return new HashSet<int>(nums.Select((num, i) => num + nums[^(i + 1)])).Count;
    }
}