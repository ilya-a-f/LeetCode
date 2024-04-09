public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var dif = (max - min) / (arr.Length - 1);
        return Enumerable.Range(0, arr.Length).Select(i => min + i * dif).ToHashSet().SetEquals(arr.ToHashSet());        
    }
}