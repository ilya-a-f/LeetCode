public class Solution
{
    public static SortedSet<int> cache =
        new(Enumerable.Range(1, 1000).Where(IsEvenDigitSum));

    public int CountEven(int num) =>
        cache.GetViewBetween(1, num).Count;

    public static bool IsEvenDigitSum(int num)
    {
        var sum = num % 10;

        while ((num /= 10) > 0)
            sum += num % 10;

        return int.IsEvenInteger(sum);
    }
}