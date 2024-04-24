public class Solution
{
    public int ArrayPairSum(int[] nums) =>
        nums.Order().Chunk(2).Sum(c => c.Min());
}