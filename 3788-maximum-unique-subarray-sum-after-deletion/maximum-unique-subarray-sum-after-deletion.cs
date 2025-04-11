public class Solution
{
    public int MaxSum(int[] nums) =>
        nums.Max() is int max && max < 0 ? max :
            nums.Where(int.IsPositive).Distinct().Sum();
}