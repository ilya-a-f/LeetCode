public class Solution
{
    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob)
    {
        var begin = Max(Parse(arriveAlice), Parse(arriveBob));
        var end = Min(Parse(leaveAlice), Parse(leaveBob));
        var days = (end - begin).Days + 1;
        return int.Clamp(days, 0, int.MaxValue);
    }

    public DateTime Parse(string date) =>
        DateTime.ParseExact($"2001-{date}", "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture);

    public DateTime Max(params DateTime[] dates) => dates.Max();

    public DateTime Min(params DateTime[] dates) => dates.Min();
}