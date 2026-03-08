using static System.Globalization.CultureInfo;

public class LogSystem
{
    const string format = "yyyy:MM:dd:HH:mm:ss";
    static readonly string[] Granularities =
        ["Year", "Month", "Day", "Hour", "Minute", "Second"];

    SortedSet<DateTime> timestamps = new();
    Dictionary<DateTime, List<int>> logs = new();

    public void Put(int id, string timestamp)
    {
        var datetime = DateTime.ParseExact(timestamp, format, InvariantCulture);

        if (!logs.TryGetValue(datetime, out var list))
            logs[datetime] = list = new();

        timestamps.Add(datetime);
        list.Add(id);
    }

    public IList<int> Retrieve(string start, string end, string granularity)
    {
        var lower = LowerDate(start, granularity);
        var upper = UpperDate(end, granularity);
        var result = new List<int>();

        foreach (var time in timestamps.GetViewBetween(lower, upper))
            result.AddRange(logs[time]);

        return result;
    }

    public DateTime LowerDate(string date, string granularity)
    {
        var i = Granularities.IndexOf(granularity);
        var d = DateTime.ParseExact(date, format, InvariantCulture);

        return new DateTime(
            i >= 0 ? d.Year   : DateTime.MinValue.Year,
            i >= 1 ? d.Month  : DateTime.MinValue.Month,
            i >= 2 ? d.Day    : DateTime.MinValue.Day,
            i >= 3 ? d.Hour   : DateTime.MinValue.Hour,
            i >= 4 ? d.Minute : DateTime.MinValue.Minute,
            i >= 5 ? d.Second : DateTime.MinValue.Second
        );
    }

    public DateTime UpperDate(string date, string granularity)
    {
        var i = Granularities.IndexOf(granularity);
        var d = DateTime.ParseExact(date, format, InvariantCulture);

        return new DateTime(
            i >= 0 ? d.Year   : DateTime.MaxValue.Year,
            i >= 1 ? d.Month  : DateTime.MaxValue.Month,
            i >= 2 ? d.Day    : GetMaxDaysInMonth(i, d),
            i >= 3 ? d.Hour   : DateTime.MaxValue.Hour,
            i >= 4 ? d.Minute : DateTime.MaxValue.Minute,
            i >= 5 ? d.Second : DateTime.MaxValue.Second
        );

        static int GetMaxDaysInMonth(int i, DateTime d) => i >= 1
            ? DateTime.DaysInMonth(d.Year, d.Month)
            : DateTime.MaxValue.Day;
    }
}