public class MyCalendarTwo
{
    public record struct Booking(int Start, int End)
    {
        public bool IsEmpty => this.Start >= this.End;

        public Booking Intersection(Booking other) => new(
            Start: Math.Max(this.Start, other.Start),
            End: Math.Min(this.End, other.End));
    }

    List<Booking> singleBooking = new();
    List<Booking> doubleBooking = new();

    public bool Book(int start, int end)
    {
        var newBooking = new Booking(start, end);

        foreach (var booking in doubleBooking)
        {
            if (!newBooking.Intersection(booking).IsEmpty)
                return false;
        }

        foreach (var booking in singleBooking)
        {
            var intersection = newBooking.Intersection(booking);
            if (!intersection.IsEmpty)
                doubleBooking.Add(intersection);
        }

        singleBooking.Add(newBooking);
        return true;
    }
}
