public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var counter = 0;
        return arr
            .Select(n => n % 2 != 0)
            .Select(isOdd => counter = isOdd ? counter + 1 : 0)
            .Any(counter => counter >= 3);
    }
}