public class MyCalendar
{
    SortedSet<int> starts = new();
    Dictionary<int, int> ends = new();

    public bool Book(int start, int end)
    {
        var prev = starts.GetViewBetween(0, end - 1).Max;
        if (ends.GetValueOrDefault(prev) > start)
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;
    }
}