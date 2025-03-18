public class MyCalendarTwo
{
    SortedList<int, int> events = new();

    public bool Book(int start, int end)
    {
        events.TryAdd(start, 0);
        events.TryAdd(end, 0);
        events[start] += 1;
        events[end] -= 1;

        var sum = 0;
        var max = 0;

        foreach (var val in events.Values)
            max = Math.Max(max, sum += val);

        if (max <= 2)
            return true;

        events[start] -= 1;
        events[end] += 1;
        return false;
    }
}
