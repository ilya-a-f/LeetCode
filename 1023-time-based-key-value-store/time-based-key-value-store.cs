record struct TimeValue(int Timestamp, string Value = null);

public class TimeMap
{
    Dictionary<string, List<TimeValue>> dict = new();

    static IComparer<TimeValue> timestampComparer =
        Comparer<TimeValue>.Create((a, b) =>
            a.Timestamp.CompareTo(b.Timestamp));

    public TimeMap() { }
    
    public void Set(string key, string value, int timestamp)
    {
        if (!dict.TryGetValue(key, out var values))
        {
            values = dict[key] = new();
            values.Add(new (0, string.Empty));
        }

        if (values[^1].Timestamp == timestamp)
            values[^1] = values[^1] with { Value = value };
        else
            values.Add(new (timestamp, value));
    }
    
    public string Get(string key, int timestamp)
    {
        if (!dict.TryGetValue(key, out var values))
            return string.Empty;

        var target = new TimeValue(timestamp);
        var index = values.BinarySearch(target, timestampComparer);
        var upperBound = Math.Abs(index + 1);
        return values[upperBound - 1].Value;
    }
}