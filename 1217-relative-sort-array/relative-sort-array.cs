public class Solution
{
    public int[] RelativeSortArray(int[] arr1, int[] arr2)
    {
        var comparer = Comparer<int>.Create((a, b) =>
        {
            var index1 = Array.IndexOf(arr2, a);
            var index2 = Array.IndexOf(arr2, b);
            index1 = index1 != -1 ? index1 : int.MaxValue;
            index2 = index2 != -1 ? index2 : int.MaxValue;

            return index1 != index2 ? index1 - index2 : a - b;
        });

        Array.Sort(arr1, comparer);
        return arr1;
    }
}