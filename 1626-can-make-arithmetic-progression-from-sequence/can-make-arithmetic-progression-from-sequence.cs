public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var (div, rem) = int.DivRem(max - min, arr.Length - 1);
        var set1 = arr.ToHashSet();
        return rem == 0 &&
            !Enumerable.Range(0, arr.Length).Select(i => min + i * div).Except(arr).Any();
    }
}