public class Solution
{
    public int[] RelativeSortArray(int[] arr1, int[] arr2)
    {
        var dic = Enumerable
            .Range(0, arr2.Length)
            .ToDictionary(i => arr2[i]);

        var comparer = Comparer<int>.Create((a, b) =>
            dic.GetValueOrDefault(a, 1000 + a) -
            dic.GetValueOrDefault(b, 1000 + b));

        Array.Sort(arr1, comparer);
        return arr1;
    }
}