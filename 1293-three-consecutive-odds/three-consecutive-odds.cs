public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr, int counter = 0) => arr
        .Select(n => counter = int.IsOddInteger(n) ? counter + 1 : 0)
        .Any(counter => counter >= 3);
}