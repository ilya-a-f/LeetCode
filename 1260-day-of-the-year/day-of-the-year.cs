public class Solution
{
    public int DayOfYear(string date) => Parse(date).DayOfYear;

    public DateTime Parse(string date) =>
        DateTime.ParseExact(date, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture);
}