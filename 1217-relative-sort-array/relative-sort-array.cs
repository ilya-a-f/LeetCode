public class Solution
{
    public int[] RelativeSortArray(int[] arr1, int[] arr2)
    {
        var dic = Enumerable
            .Range(0, arr2.Length)
            .ToDictionary(i => arr2[i]);

        var comparer = Comparer<int>.Create((a, b) =>
        {
            var i1 = dic.GetValueOrDefault(a, int.MaxValue);
            var i2 = dic.GetValueOrDefault(b, int.MaxValue);
            return i1 != i2 ? i1 - i2 : a - b;
        });

        Array.Sort(arr1, comparer);
        return arr1;
    }
}
