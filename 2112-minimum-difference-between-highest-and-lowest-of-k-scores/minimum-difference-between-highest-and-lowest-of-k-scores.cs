public class Solution
{
    public int MinimumDifference(int[] nums, int k)
    {
        return nums.Order().Skip(k - 1).Zip(nums.Order()).Min(p => p.First - p.Second);
    }
}