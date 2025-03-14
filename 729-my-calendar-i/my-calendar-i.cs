public class MyCalendar
{
    SortedSet<int> starts = new();
    Dictionary<int, int> ends = new();

    public MyCalendar()
    {
        starts.Add(int.MinValue);
        starts.Add(int.MaxValue);
        ends[int.MinValue] = int.MinValue;
        ends[int.MaxValue] = int.MaxValue;
    }

    public bool Book(int start, int end)
    {
        var prevStart = starts.GetViewBetween(int.MinValue, end - 1).Max;
        var prevEnd = ends[prevStart];

        if (prevEnd > start)
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;
    }
}