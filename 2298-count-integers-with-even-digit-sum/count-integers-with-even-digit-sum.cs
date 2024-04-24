public class Solution
{
    public static List<int> cache;

    static Solution()
    {
        var sum = 0;
        cache = Enumerable.Range(1, 1000)
            .Select(num => sum += IsEvenDigitSum(num) ? 1 : 0)
            .ToList();
    }

    public int CountEven(int num) => cache[num - 1];

    public static bool IsEvenDigitSum(int num)
    {
        var sum = num % 10;

        while ((num /= 10) > 0)
            sum += num % 10;

        return int.IsEvenInteger(sum);
    }
}