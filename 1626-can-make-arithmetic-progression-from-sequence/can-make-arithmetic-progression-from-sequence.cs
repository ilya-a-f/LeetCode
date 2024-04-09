public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        var min = arr.Min();
        var max = arr.Max();
        var dif = (max - min) / (arr.Length - 1);
        var set = arr.ToHashSet();
        Console.WriteLine(string.Join(", ", set));
        return (set.Count() == 1 || set.Count() == arr.Length) &&
            set.Except(Enumerable.Range(0, arr.Length).Select(i => min + i * dif)).Count() == 0;
    }
}