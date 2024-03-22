public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c) =>
    (
        from i in Enumerable.Range(0, arr.Length - 2)
        from j in Enumerable.Range(i + 1, arr.Length - i - 1)
        from k in Enumerable.Range(j + 1, arr.Length - j - 1)
        where
            Math.Abs(arr[i] - arr[j]) <= a &&
            Math.Abs(arr[j] - arr[k]) <= b &&
            Math.Abs(arr[i] - arr[k]) <= c
        select (i, j, k)
    ).Count();
}