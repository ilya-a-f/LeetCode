public class Solution
{
    public int FindMinArrowShots(int[][] points)
    {
        var result = 0;
        var intersection = Interval.Empty;
        //var intervals = Array.ConvertAll(points, Interval.FromPoint);
        //Array.Sort(intervals);

        foreach (var point in points.OrderBy(p => p[0]))
        {
            var interval = Interval.FromPoint(point);
            intersection = interval.GetIntersection(intersection);
            if (intersection.IsEmpty)
            {
                result += 1;
                intersection = interval;
            }
        }

        return result;
    }
}

public record struct Interval(int Start, int End): IComparable<Interval>
{
    public bool IsIntersecting(Interval other) =>
        this.Start <= other.End && other.Start <= this.End;

    public Interval GetIntersection(Interval other) => new(
        Start: Math.Max(this.Start, other.Start),
        End: Math.Min(this.End, other.End));

    public int CompareTo(Interval other) =>
        (this.Start, this.End).CompareTo((other.Start, other.End));

    public bool IsEmpty => this.Start > this.End;

    public static Interval Empty =>
        new Interval(int.MaxValue, int.MinValue);

    public static Interval FromPoint(int[] point) =>
        new Interval(point[0], point[1]);
}