public class Solution
{
    public int[] KthSmallestPrimeFraction(int[] arr, int k)
    {
        var list = new List<(double f, int a, int b)>();

        for (var i = 0; i < arr.Length - 1; i++)
        for (var j = i + 1; j < arr.Length; j++)
        {
            list.Add((1d * arr[i] / arr[j], arr[i], arr[j]));
        }

        list.Sort((a, b) => a.f.CompareTo(b.f));
        var p = list.ElementAt(k - 1);
        return [p.a, p.b];
    }
}