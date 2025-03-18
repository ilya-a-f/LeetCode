public class MyCalendarThree
{
    SortedList<int, int> events = new();

    public int Book(int start, int end)
    {
        events.TryAdd(start, 0);
        events.TryAdd(end, 0);
        events[start] += 1;
        events[end] -= 1;

        var sum = 0;
        var max = 0;

        foreach (var @event in events)
            max = Math.Max(max, sum += @event.Value);

        return max;
    }
}
