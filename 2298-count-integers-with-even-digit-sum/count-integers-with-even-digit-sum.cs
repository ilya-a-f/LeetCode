public class Solution
{
    public static int[] cache;

    static Solution()
    {
        var sum = 0;
        cache = new int[1001];
        for (var i = 1; i <= 1000; i++)
            cache[i] = sum += IsEvenDigitSum(i) ? 1 : 0;
    }

    public int CountEven(int num) => cache[num];

    public static bool IsEvenDigitSum(int num)
    {
        var sum = num % 10;

        while ((num /= 10) > 0)
            sum += num % 10;

        return int.IsEvenInteger(sum);
    }
}