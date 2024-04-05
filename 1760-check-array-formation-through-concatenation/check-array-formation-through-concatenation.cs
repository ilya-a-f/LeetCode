public class Solution
{
    public bool CanFormArray(int[] arr, int[][] pieces)
    {
        var dic = Enumerable.Range(0, arr.Length).ToDictionary(i => arr[i]);
        return pieces
            .OrderBy(p => dic.GetValueOrDefault(p[0]))
            .SelectMany(p => p)
            .SequenceEqual(arr);
    }
}