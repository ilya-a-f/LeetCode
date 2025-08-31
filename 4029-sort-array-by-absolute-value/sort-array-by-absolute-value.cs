public class Solution
{
    public int[] SortByAbsoluteValue(int[] nums) =>
        nums.OrderBy(Math.Abs).ToArray();
}