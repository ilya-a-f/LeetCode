public class Solution
{
    public bool CanFormArray(int[] arr, int[][] pieces) => pieces
        .OrderBy(p => Array.IndexOf(arr, p[0]))
        .SelectMany(p => p)
        .SequenceEqual(arr);
}