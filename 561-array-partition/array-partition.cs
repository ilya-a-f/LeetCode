public class Solution
{
    public int ArrayPairSum(int[] nums) =>
        nums.Order().Where((_, i) => int.IsEvenInteger(i)).Sum();
}