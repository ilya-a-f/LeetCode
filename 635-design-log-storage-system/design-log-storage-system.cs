using static System.Globalization.CultureInfo;

public class LogSystem
{
    SortedSet<DateTime> timestamps = new();
    Dictionary<DateTime, List<int>> logs = new(); 
    const string format = "yyyy:MM:dd:HH:mm:ss";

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
        var datetime = DateTime.ParseExact(date, format, InvariantCulture);

        if (granularity == "Second")
            return datetime;
        else
            datetime = datetime.AddSeconds(-datetime.Second);
        
        if (granularity == "Minute")
            return datetime;
        else
            datetime = datetime.AddMinutes(-datetime.Minute);

        if (granularity == "Hour")
            return datetime;
        else
            datetime = datetime.AddHours(-datetime.Hour);
        
        if (granularity == "Day")
            return datetime;
        else
            datetime = datetime.AddDays(1 - datetime.Day);
        
        if (granularity == "Month")
            return datetime;
        else
            datetime = datetime.AddMonths(1 - datetime.Month);
        
        if (granularity == "Year")
            return datetime;
        else
            datetime = datetime.AddYears(-datetime.Year);
        
        return datetime;
    }

    public DateTime UpperDate(string date, string granularity)
    {
        var datetime = DateTime.ParseExact(date, format, InvariantCulture);
        var days = DateTime.DaysInMonth(datetime.Year, datetime.Month);

        if (granularity == "Second")
            return datetime;
        else
            datetime = datetime.AddSeconds(59-datetime.Second);
        
        if (granularity == "Minute")
            return datetime;
        else
            datetime = datetime.AddMinutes(59-datetime.Minute);

        if (granularity == "Hour")
            return datetime;
        else
            datetime = datetime.AddHours(23-datetime.Hour);    
        
        if (granularity == "Day")
            return datetime;
        else
            datetime = datetime.AddDays(days-datetime.Day);
        
        if (granularity == "Month")
            return datetime;
        else
            datetime = datetime.AddMonths(12-datetime.Month);
        
        if (granularity == "Year")
            return datetime;
        else
            datetime = datetime.AddYears(datetime.Year-datetime.Year);
        
        return datetime;
    }
}