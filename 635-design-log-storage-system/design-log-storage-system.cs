public class LogSystem
{
    static readonly string[] Granularities =
        ["Year", "Month", "Day", "Hour", "Minute", "Second"];

    // Character prefix lengths per granularity in "yyyy:MM:dd:HH:mm:ss"
    static readonly int[] PrefixLen = [4, 7, 10, 13, 16, 19];

    // Floor suffixes: set all sub-granularity components to their minimum values
    static readonly string[] LowerSuffix =
        [":01:01:00:00:00", ":01:00:00:00", ":00:00:00", ":00:00", ":00", ""];

    // Ceil suffixes: set all sub-granularity components to their maximum values
    // :31 is safe as the day ceiling — no valid stored timestamp can exceed a real calendar day
    static readonly string[] UpperSuffix =
        [":12:31:23:59:59", ":31:23:59:59", ":23:59:59", ":59:59", ":59", ""];

    SortedSet<string> timestamps = new();        // raw strings; zero-padding makes lex order == chrono order
    Dictionary<string, List<int>> logs = new();  // keyed by raw timestamp string

    public void Put(int id, string timestamp)
    {
        // Store the raw string directly — the fixed zero-padded format needs no parsing
        if (!logs.TryGetValue(timestamp, out var list))
            logs[timestamp] = list = new();

        timestamps.Add(timestamp);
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

    public string LowerDate(string date, string granularity)
    {
        var i = Array.IndexOf(Granularities, granularity);
        // Slice the granularity-level prefix, then pad with minimum sub-granularity values
        return date[..PrefixLen[i]] + LowerSuffix[i];
    }

    public string UpperDate(string date, string granularity)
    {
        var i = Array.IndexOf(Granularities, granularity);
        // Slice the granularity-level prefix, then pad with maximum sub-granularity values
        return date[..PrefixLen[i]] + UpperSuffix[i];
    }
}