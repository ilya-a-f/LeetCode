public class Solution
{
    public int ArrayPairSum(int[] nums) =>
        nums.Order().Where((_, i) => (i & 1) == 0).Sum();
}