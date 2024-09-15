public class Solution
{
    static int[] numberOfdays = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    public int NumberOfDays(int year, int month)
    {
        if (month == 2 &&
            year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
            return 29;

        return numberOfdays[month - 1];
    }
}