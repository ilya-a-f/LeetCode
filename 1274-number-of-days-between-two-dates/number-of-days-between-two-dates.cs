public class Solution
{
    public int DaysBetweenDates(string date1, string date2) =>
        Math.Abs((Parse(date1) - Parse(date2)).Days);

    public DateTime Parse(string date) =>
        DateTime.ParseExact(date, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture);
}