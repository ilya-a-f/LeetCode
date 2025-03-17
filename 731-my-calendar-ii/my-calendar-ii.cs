public class MyCalendarTwo
{
    record struct Interval(int Start, int End)
    {
        public bool IsOverlapping(Interval other) =>
            this.Start < other.End && other.Start < End;

        public Interval Overlap(Interval other) => new Interval(
            Math.Max(this.Start, other.Start),
            Math.Min(this.End, other.End));
    }

    List<Interval> singleBooking = new();
    List<Interval> doubleBooking = new();

    public bool Book(int start, int end)
    {
        var interval = new Interval(start, end);

        foreach (var db in doubleBooking)
            if (db.IsOverlapping(interval))
                return false;

        foreach (var sb in singleBooking)
            if (interval.IsOverlapping(sb))
                doubleBooking.Add(interval.Overlap(sb));

        singleBooking.Add(interval);
        return true;
    }
}
