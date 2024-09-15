public class Solution
{
    private static readonly IReadOnlyList<int> numberOfdays =
        [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

    public int NumberOfDays(int year, int month)
    {
        bool IsLeap() => year % 4 == 0 && year % 100 != 0 || year % 400 == 0;
        return numberOfdays[month - 1] + (month == 2 && IsLeap() ? 1 : 0);
    }
}