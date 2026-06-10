public class Solution
{
    public int CountNumbersWithUniqueDigits(int n)
    {
        var count = 1;
        var result = 1;

        for (var i = 1; i <= n; i++)
        {
            var digits = i == 1 ? 9 : 10;
            var left = digits - i + 1;
            result += count *= left;
        }

        return result;
    }
}