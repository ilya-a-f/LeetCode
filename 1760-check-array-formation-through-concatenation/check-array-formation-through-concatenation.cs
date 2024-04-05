public class Solution
{
    public bool CanFormArray(int[] arr, int[][] pieces)
    {
        var dic = pieces.ToDictionary(p => p[0]);
        return arr.SelectMany(a => dic.GetValueOrDefault(a) ?? []).SequenceEqual(arr);
    }
}