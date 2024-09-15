public class Solution
{
    static readonly IReadOnlyList<int> numberOfdays =
        [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

    public int NumberOfDays(int year, int month)
    {
        return (month == 2 && IsLeap()) ? 29 : numberOfdays[month - 1];

        bool IsLeap() => year % 4 == 0 && year % 100 != 0 || year % 400 == 0;
    }
}