public class MyCalendar
{
    SortedSet<int> starts = new();
    Dictionary<int, int> ends = new();

    public MyCalendar()
    {
        starts.Add(int.MinValue);
        starts.Add(int.MaxValue);
    }

    public bool Book(int start, int end)
    {
        var prevStart = starts.GetViewBetween(int.MinValue, start).Max;
        var nextStart = starts.GetViewBetween(start, int.MaxValue).Min;
        var prevEnd = ends.GetValueOrDefault(prevStart, int.MinValue);

        if (prevEnd > start || nextStart < end)
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;
    }
}