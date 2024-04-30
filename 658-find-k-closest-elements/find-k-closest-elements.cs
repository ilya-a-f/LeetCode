public class Solution
{
    public IList<int> FindClosestElements(int[] arr, int k, int x)
    {
        var comparer = Comparer<int>.Create((a, b) =>
        {
            var d = Math.Abs(a - x) - Math.Abs(b - x);
            return d != 0 ? d : a - b;
        });

        return arr.Order(comparer).Take(k).Order().ToList();
    }
}