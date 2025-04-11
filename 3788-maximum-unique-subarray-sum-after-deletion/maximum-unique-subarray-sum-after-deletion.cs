public class Solution
{
    public int MaxSum(int[] nums) =>
        nums.All(int.IsNegative) ? nums.Max() :
            nums.Where(int.IsPositive).Distinct().Sum();
}