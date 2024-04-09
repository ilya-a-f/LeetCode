public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var dif = (max - min) / (arr.Length - 1);
        var set = arr.ToHashSet();

        return
            set.Count() == 1 ||
            set.Count() == arr.Length &&
            Enumerable.Range(0, arr.Length).All(i => set.Contains(min + i * dif));
    }
}