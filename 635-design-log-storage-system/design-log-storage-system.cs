using static System.Globalization.CultureInfo;

public class LogSystem
{
    SortedSet<DateTime> timestamps = new();
    Dictionary<DateTime, List<int>> logs = new(); 

    const string format = "yyyy:MM:dd:HH:mm:ss";
    static readonly string[] Levels =
        ["Year", "Month", "Day", "Hour", "Minute", "Second"];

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
        var view = timestamps.GetViewBetween(lower, upper);
        var result = new List<int>();

        foreach (var time in view)
            result.AddRange(logs[time]);

        return result;
    }

    public DateTime LowerDate(string date, string granularity)
    {
        var dt = DateTime.ParseExact(date, format, InvariantCulture);
        var lv = Levels.IndexOf(granularity);

        return new DateTime(
            lv >= 0 ? dt.Year   : 0,
            lv >= 1 ? dt.Month  : 1,
            lv >= 2 ? dt.Day    : 1,
            lv >= 3 ? dt.Hour   : 0,
            lv >= 4 ? dt.Minute : 0,
            lv >= 5 ? dt.Second : 0
        );
    }

    public DateTime UpperDate(string date, string granularity)
    {
        var dt = DateTime.ParseExact(date, format, InvariantCulture);
        int lv = Levels.IndexOf(granularity);
        var month = DateTime.DaysInMonth(dt.Year, dt.Month);

        return new DateTime(
            lv >= 0 ? dt.Year   : 9999,
            lv >= 1 ? dt.Month  : 12,
            lv >= 2 ? dt.Day    : month,
            lv >= 3 ? dt.Hour   : 23,
            lv >= 4 ? dt.Minute : 59,
            lv >= 5 ? dt.Second : 59
        );
    }

}