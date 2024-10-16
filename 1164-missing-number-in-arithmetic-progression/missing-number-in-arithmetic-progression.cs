public class Solution
{
    public int MissingNumber(int[] arr) =>
    (
        from i in Enumerable.Range(0, arr.Length)
        let d = (arr[^1] - arr[0]) / arr.Length
        let n = arr[0] + d * i
        where arr[i] != n
        select n
    ).FirstOrDefault(arr[0]);
}