public class Solution
{
    public int[] RelativeSortArray(int[] arr1, int[] arr2)
    {
        var dic = Enumerable
            .Range(0, arr2.Length)
            .ToDictionary(i => arr2[i]);

        var comparer = Comparer<int>.Create((a, b) =>
            dic.GetValueOrDefault(a, a + arr2.Length) -
            dic.GetValueOrDefault(b, b + arr2.Length));

        Array.Sort(arr1, comparer);
        return arr1;
    }
}