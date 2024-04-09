public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var dif = (max - min) / (arr.Length - 1);
        var set = arr.ToHashSet();
        var set2 = Enumerable.Range(0, arr.Length).Select(i => min + i * dif).ToHashSet();

        return set.SetEquals(set2);
    }
}