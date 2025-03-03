public class Solution
{
    public int[] PivotArray(int[] nums, int pivot) =>
        nums.OrderBy(n => Math.Sign(n - pivot)).ToArray();
}