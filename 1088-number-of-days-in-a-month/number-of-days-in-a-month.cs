public class Solution
{
    static int[] days = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    public int NumberOfDays(int year, int month)
    {
        if (month == 2)
            return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0) ? 29 : 28;

        return days[month - 1];
    }
}