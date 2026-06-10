public class Solution
{
    const int MaxN = 8;

    static readonly int[] answer = GetAnswer(MaxN);

    public int CountNumbersWithUniqueDigits(int n) => answer[n];

    static int[] GetAnswer(int n)
    {
        var total = new int[n + 1];
        var count = total[0] = 1;

        for (var i = 1; i <= n; i++)
        {
            var digits = (i == 1 ? 10 : 11) - i;
            total[i] = total[i - 1] + (count *= digits);
        }

        return total;
    }
}