public class Solution
{
    const int MaxN = 8;

    static readonly int[] answer = GetAnswer(MaxN);

    public int CountNumbersWithUniqueDigits(int n) => answer[n];

    static int[] GetAnswer(int n)
    {
        var total = new int[n + 1];
        var count = new int[n + 1];
        total[0] = count[0] = 1;

        for (var i = 1; i <= n; i++)
        {
            var freeDigits = (i == 1 ? 10 : 11) - i;
            count[i] = count[i - 1] * freeDigits;
            total[i] = total[i - 1] + count[i];
        }

        return total;
    }
}