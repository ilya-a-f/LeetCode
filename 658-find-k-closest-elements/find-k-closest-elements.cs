public class Solution
{
    public IList<int> FindClosestElements(int[] arr, int k, int x)
    {
        var comparer = Comparer<int>.Create((a, b) =>
            (Math.Abs(a - x), a).CompareTo((Math.Abs(b - x), b)));

        return arr.Order(comparer).Take(k).Order().ToList();
    }
}