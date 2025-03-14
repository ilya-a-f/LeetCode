public class MyCalendar
{
    SortedSet<int> starts = new()
    {
        int.MinValue,
        int.MaxValue,
    };

    Dictionary<int, int> ends = new() // start -> end
    {
        [int.MinValue] = int.MinValue,
        [int.MaxValue] = int.MaxValue,
    };

    public bool Book(int start, int end)
    {
        var prev = starts.GetViewBetween(int.MinValue, start).Max;
        var next = starts.GetViewBetween(start, int.MaxValue).Min;

        if (Intersect(start, end, prev, ends[prev]) ||
            Intersect(start, end, next, ends[next]))
            return false;

        starts.Add(start);
        ends[start] = end;
        return true;

        bool Intersect(int start1, int end1, int start2, int end2) =>
            start1 < end2 && start2 < end1;
    }
}