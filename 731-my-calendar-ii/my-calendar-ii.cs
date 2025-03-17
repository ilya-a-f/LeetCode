public class MyCalendarTwo
{
    List<int> times = new(), events = new();

    public bool Book(int start, int end)
    {
        var i = InsertTime(start);
        var j = InsertTime(end);

        events[i] += 1;
        events[j] -= 1;

        var sum = 0;

        foreach (var @event in events)
        {
            if ((sum += @event) >= 3)
            {
                events[i] -= 1;
                events[j] += 1;
                return false;
            }
        }

        return true;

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
