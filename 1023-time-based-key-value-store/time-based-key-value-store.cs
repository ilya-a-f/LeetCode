public class TimeMap
{
    record struct TimeValue(int Timestamp, string Value);

    Dictionary<string, List<TimeValue>> dict = new();

    IComparer<TimeValue> timestampComparer =
        Comparer<TimeValue>.Create((a, b) => a.Timestamp - b.Timestamp);
    
    public void Set(string key, string value, int timestamp)
    {
        if (!dict.TryGetValue(key, out var values))
            values = dict[key] = new();

        values.Add(new TimeValue(timestamp, value));
    }
    
    public string Get(string key, int timestamp)
    {
        if (!dict.TryGetValue(key, out var values))
            return string.Empty;

        var target = new TimeValue(timestamp, string.Empty);
        var index = values.BinarySearch(target, timestampComparer);
        var upperBound = Math.Abs(index + 1);
        var value = values.ElementAtOrDefault(upperBound - 1);
        return value.Value ?? string.Empty;
    }
}