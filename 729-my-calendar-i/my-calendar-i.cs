public class MyCalendar
{
    SortedSet<int> starts = new();
    Dictionary<int, int> ends = new();

    public bool Book(int start, int end)
    {
        var prevStart = starts.GetViewBetween(int.MinValue, end - 1).Max;
        if (ends.GetValueOrDefault(prevStart) > start)
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;
    }
}