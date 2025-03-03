public class Solution
{
    public int[] PivotArray(int[] nums, int pivot) => nums
        .GroupBy(num => Math.Sign(num - pivot))
        .OrderBy(gr => gr.Key)
        .SelectMany(gr => gr)
        .ToArray();
}