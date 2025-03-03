public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        var comparer = Comparer<int>.Create((int a, int b) =>
            Math.Sign(a - pivot) - Math.Sign(b - pivot));

        return nums.Order(comparer).ToArray();
    }
}