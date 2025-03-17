public class MyCalendarTwo
{
    record struct Interval(int Start, int End)
    {
        public bool IsValid => this.Start < this.End;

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
            if (db.Overlap(interval).IsValid)
                return false;

        foreach (var sb in singleBooking)
            if (interval.Overlap(sb) is var overlap && overlap.IsValid)
                doubleBooking.Add(overlap);

        singleBooking.Add(interval);
        return true;
    }
}
