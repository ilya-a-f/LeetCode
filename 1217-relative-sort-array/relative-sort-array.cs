public class Solution
{
    public int[] RelativeSortArray(int[] arr1, int[] arr2) =>
        arr1.OrderBy(a => Array.IndexOf(arr2, a) >=  0 ? Array.IndexOf(arr2, a) : int.MaxValue).ThenBy(a => a).ToArray();
}