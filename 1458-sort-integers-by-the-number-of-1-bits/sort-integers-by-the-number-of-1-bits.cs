public class Solution
{
    public int[] SortByBits(int[] arr)
    {
        var comparer = Comparer<int>.Create((a, b) =>
        {
            var na = int.PopCount(a);
            var nb = int.PopCount(b);

            return na != nb ? na - nb : a - b;

        });

        Array.Sort(arr, comparer);
        return arr;
    }
}