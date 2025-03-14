public class MyCalendar
{
    SortedSet<int?> starts = new();
    Dictionary<int, int> ends = new(); // start -> end

    public bool Book(int start, int end)
    {
        var prevStart = starts.GetViewBetween(int.MinValue, start).Max;
        var nextStart = starts.GetViewBetween(start, int.MaxValue).Min;

        if (prevStart.HasValue && ends[prevStart.Value] > start ||
            nextStart < end)
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;
    }
}