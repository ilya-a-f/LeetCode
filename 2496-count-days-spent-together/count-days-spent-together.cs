public class Solution
{
    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob)
    {
        var begin = Math.Max(Parse(arriveAlice), Parse(arriveBob));
        var end = Math.Min(Parse(leaveAlice), Parse(leaveBob));
        return Math.Max(end - begin + 1, 0);
    }

    public int Parse(string date) =>
        DateTime.ParseExact($"2001-{date}", "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture).DayOfYear;
}