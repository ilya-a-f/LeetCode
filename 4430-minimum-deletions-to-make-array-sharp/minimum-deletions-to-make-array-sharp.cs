public class Solution
{
    public int MinDeletions(int[] nums) =>
        nums.Skip(1).Zip(nums).Count(p => p.First == p.Second);
}