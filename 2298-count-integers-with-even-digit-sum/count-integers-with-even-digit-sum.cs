public class Solution
{
    static int[] cache = new int[1001];

    static Solution()
    {
        for (var i = 1; i <= 1000; i++)
            cache[i] = cache[i - 1] + (IsEvenDigitSum(i) ? 1 : 0);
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