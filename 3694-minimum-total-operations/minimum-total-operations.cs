public class Solution
{
    public int MinOperations(int[] nums) =>
        nums.Skip(1).Zip(nums).Sum(p => p.First != p.Second ? 1 : 0);
}