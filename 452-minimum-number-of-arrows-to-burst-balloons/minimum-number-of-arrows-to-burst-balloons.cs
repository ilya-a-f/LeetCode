public class Solution
{
    public record struct Interval(int Start, int End)
    {
        public bool IsIntersecting(Interval other) =>
            this.Start <= other.End && other.Start <= this.End;

        public Interval GetIntersection(Interval other) => new(
            Start: Math.Max(this.Start, other.Start),
            End: Math.Min(this.End, other.End));
    }

    public int FindMinArrowShots(int[][] points)
    {
        var result = 0;
        var intersection = null as Interval?;
        var ordered = points.OrderBy(p => p[0]).ThenBy(p => p[1]);

        foreach (var point in ordered)
        {
            var interval = new Interval(point[0], point[1]);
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