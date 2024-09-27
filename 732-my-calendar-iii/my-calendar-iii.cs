public class MyCalendarThree
{
    List<int> times = new(), events = new();

    public int Book(int start, int end)
    {
        var i = InsertTime(start);
        var j = InsertTime(end);

        events[i] += 1;
        events[j] -= 1;

        var sum = 0;
        var max = 0;

        foreach (var @event in events)
            max = Math.Max(max, sum += @event);

        return max;

        int InsertTime(int time)
        {
            var i = times.BinarySearch(time);

            if (i < 0)
            {
                i = ~i;
                times.Insert(i, time);
                events.Insert(i, 0);
            }

            return i;
        }
    }
}
