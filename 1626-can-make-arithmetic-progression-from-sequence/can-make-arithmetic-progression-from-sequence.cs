public class Solution
{
    public bool CanMakeArithmeticProgression(int[] arr) =>
        arr.Order().Zip(arr.Order().Skip(1), (a, b) => b - a).GroupBy(a => a).Count() == 1;
}