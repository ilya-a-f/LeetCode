public class Solution
{
    public record struct Interval(int Start, int End): IComparable<Interval>
    {
        public bool IsIntersecting(Interval other) =>
            this.Start <= other.End && other.Start <= this.End;

        public Interval GetIntersection(Interval other) => new(
            Start: Math.Max(this.Start, other.Start),
            End: Math.Min(this.End, other.End));
        
        public int CompareTo(Interval other) =>
            (this.Start, this.End).CompareTo((other.Start, other.End));
    }

    public int FindMinArrowShots(int[][] points)
    {
        var result = 0;
        var intersection = null as Interval?;
        var intervals = points.Select(p => new Interval(p[0], p[1]));

        foreach (var interval in intervals.Order())
        {
            if (intersection != null && interval.IsIntersecting(intersection.Value))
            {
                intersection = interval.GetIntersection(intersection.Value);
            }
            else
            {
                result += 1;
                intersection = interval;
            }

            
        }

        return result;
    }
}