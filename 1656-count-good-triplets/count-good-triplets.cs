public class Solution
{
    public int CountGoodTriplets(int[] arr, int a, int b, int c) =>
    (
        from i in Enumerable.Range(0, arr.Length)
        from j in Enumerable.Range(0, arr.Length)
        from k in Enumerable.Range(0, arr.Length)
        where i < j && j < k
        where Math.Abs(arr[i] - arr[j]) <= a
        where Math.Abs(arr[j] - arr[k]) <= b
        where Math.Abs(arr[i] - arr[k]) <= c
        select (i, j, k)
    ).Count();
}