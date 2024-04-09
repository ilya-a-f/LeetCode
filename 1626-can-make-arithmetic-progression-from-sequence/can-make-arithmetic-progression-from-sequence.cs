public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr)
    {
        Array.Sort(arr);
        return arr.Zip(arr.Skip(1), (a, b) => b - a).GroupBy(a => a).Count() == 1;
    }
}