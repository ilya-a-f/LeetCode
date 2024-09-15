public class Solution
{
    static int[] numberOfdays = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    public int NumberOfDays(int year, int month)
    {
        var isLeap = year % 4 == 0 && year % 100 != 0 || year % 400 == 0;
        return (month == 2 && isLeap) ? 29 : numberOfdays[month - 1];
    }
}