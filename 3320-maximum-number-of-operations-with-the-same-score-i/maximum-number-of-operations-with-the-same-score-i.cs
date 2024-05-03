public class Solution
{
    public int MaxOperations(int[] nums) =>
        nums.Chunk(2).TakeWhile(c => c.Length == 2 && c.Sum() == nums[0] + nums[1]).Count();
}