public class Solution
{
    public int[] PivotArray(int[] nums, int pivot)
    {
        var comparer = Comparer<int>.Create((int a, int b) =>
            a.CompareTo(pivot).CompareTo(b.CompareTo(pivot)));

        return nums.Order(comparer).ToArray();
    }
}