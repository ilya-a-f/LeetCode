public class Solution
{
    public int[] SortByBits(int[] arr)
    {
        var comparer = Comparer<int>.Create((a, b) =>
            int.PopCount(a) != int.PopCount(b) ? int.PopCount(a) - int.PopCount(b) : a - b);

        Array.Sort(arr, comparer);
        return arr;
    }
}