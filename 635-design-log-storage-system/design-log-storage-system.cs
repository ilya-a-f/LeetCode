public class LogSystem
{
    static readonly string Format = "yyyy:MM:dd:HH:mm:ss";
    static readonly string MinDate = DateTime.MinValue.ToString(Format);
    static readonly string MaxDate = DateTime.MaxValue.ToString(Format);

    SortedSet<string> timestamps = new(StringComparer.Ordinal);
    Dictionary<string, List<int>> logs = new(StringComparer.Ordinal);

    public void Put(int id, string timestamp)
    {
        if (!logs.TryGetValue(timestamp, out var list))
        {
            logs[timestamp] = list = new();
            timestamps.Add(timestamp);
        }

        list.Add(id);
    }

    public IList<int> Retrieve(string start, string end, string granularity)
    {
        var i = granularity switch
        {
            "Year"   =>  4,
            "Month"  =>  7,
            "Day"    => 10,
            "Hour"   => 13,
            "Minute" => 16,
            "Second" => 19,
                   _ =>  0,
        };

        var result = new List<int>();
        var lower = start[..i] + MinDate[i..];
        var upper =   end[..i] + MaxDate[i..];

        foreach (var time in timestamps.GetViewBetween(lower, upper))
            result.AddRange(logs[time]);

        return result;
    }
}