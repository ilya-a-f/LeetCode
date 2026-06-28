public class Solution
{
    public int MaximumElementAfterDecrementingAndRearranging(int[] arr) =>
        arr.Order().Aggregate(0, (a, c) => Math.Min(a + 1, c));
}