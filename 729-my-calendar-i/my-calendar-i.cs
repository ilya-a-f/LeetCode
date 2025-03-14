public class MyCalendar
{
    SortedSet<int> starts = new([int.MinValue, int.MaxValue]);
    Dictionary<int, int> intervals = new()
    {
        [int.MinValue] = int.MinValue,
        [int.MaxValue] = int.MaxValue,
    }; //[int.MinValue, int.MaxValue]);

    public bool Book(int start, int end)
    {
        var prevStart = starts.GetViewBetween(int.MinValue, start).Max;
        var nextStart = starts.GetViewBetween(start, int.MaxValue).Min;
        var prevEnd = intervals.GetValueOrDefault(prevStart);
        var nextEnd = intervals.GetValueOrDefault(nextStart);

        if (Intersect(start, end, prevStart, prevEnd) ||
            Intersect(start, end, nextStart, nextEnd))
            return false;

        starts.Add(start);
        intervals[start] = end;
        return true;

        bool Intersect(int start1, int end1, int start2, int end2) =>
            start1 < end2 && start2 < end1;
    }
}