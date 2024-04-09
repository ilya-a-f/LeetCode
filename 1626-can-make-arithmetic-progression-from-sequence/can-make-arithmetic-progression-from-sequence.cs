public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var diff = (max - min) / (arr.Length - 1);
        var set1 = arr.ToHashSet();
        var set2 = Enumerable.Range(0, arr.Length).Select(i => min + i * diff).ToHashSet();
        return set1.SetEquals(set2);
    }
}