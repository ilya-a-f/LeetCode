public class Solution
{
    public int[] PivotArray(int[] nums, int pivot) =>
        [..nums.OrderBy(num => Math.Sign(num - pivot))];
}