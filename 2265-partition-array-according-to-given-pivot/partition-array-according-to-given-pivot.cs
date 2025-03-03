public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        return nums.OrderBy(num => Math.Sign(num - pivot)).ToArray();
    }
}