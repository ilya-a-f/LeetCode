record struct TimeValue(int Timestamp, string Value);

public class TimeMap
{
    Dictionary<string, List<TimeValue>> dict = new();

    static IComparer<TimeValue> timestampComparer =
        Comparer<TimeValue>.Create((a, b) => a.Timestamp - b.Timestamp);

    public TimeMap() { }
    
    public void Set(string key, string value, int timestamp)
    {
        dict.TryAdd(key, new());
        dict[key].Add(new (timestamp, value));
    }
    
    public string Get(string key, int timestamp)
    {
        if (!dict.TryGetValue(key, out var values))
            return string.Empty;

        var target = new TimeValue(timestamp, Value: null);
        var index = values.BinarySearch(target, timestampComparer);
        var upperBound = Math.Abs(index + 1);
        var value = values.ElementAtOrDefault(upperBound - 1);
        return value.Value ?? string.Empty;
    }
}