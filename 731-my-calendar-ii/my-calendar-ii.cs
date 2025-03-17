public class MyCalendarTwo
{
    SortedSet<int> times = new();
    Dictionary<int, int> bookings = new();

    public bool Book(int start, int end)
    {
        times.Add(start);
        times.Add(end);
        
        bookings[start] = bookings.GetValueOrDefault(start) + 1;
        bookings[end] = bookings.GetValueOrDefault(end) - 1;

        var booking = 0;

        foreach (var time in times.GetViewBetween(0, end - 1))
        {
            booking += bookings[time];

            if (booking > 2)
            {
                bookings[start] -= 1;
                bookings[end] += 1;
                return false;
            }
        }
            
        return true;
    }
}
