public class Solution
{
    public int MinimumDifference(int[] nums, int k)
    {
        Array.Sort(nums);
        return nums.Skip(k - 1).Zip(nums).Min(p => p.First - p.Second);
    }
}