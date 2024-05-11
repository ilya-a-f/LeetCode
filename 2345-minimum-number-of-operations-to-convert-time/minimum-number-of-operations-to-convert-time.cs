public class Solution
{
    public int[] increase = new[] { 1, 5, 15, 60 };

    public int ConvertTime(string current, string correct)
    {
        var beg = TimeOnly.Parse(current);
        var end = TimeOnly.Parse(correct);
        var diff = (int)(end - beg).TotalMinutes;

        return increase.OrderDescending().Sum(inc =>
        {
            (var n, diff) = int.DivRem(diff, inc);
            return n;
        });
    }
}