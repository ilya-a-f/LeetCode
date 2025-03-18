public class MyCalendarTwo
{
    public record struct Booking(int Start, int End)
    {
        public bool Intersecting(Booking other) =>
            this.Start < other.End && other.Start < this.End;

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
            if (newBooking.Intersecting(booking))
                return false;
        }

        foreach (var booking in singleBooking)
        {
            if (newBooking.Intersecting(booking))
            {
                var intersection = newBooking.Intersection(booking);
                doubleBooking.Add(intersection);
            }
        }

        singleBooking.Add(newBooking);
        return true;
    }
}
