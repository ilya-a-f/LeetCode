public class Solution
{
    static readonly IComparer<int[]> comparer =
        Comparer<int[]>.Create((a, b) => Math.Sign(1L * a[0] - b[0]));

    public int FindMinArrowShots(int[][] points)
    {
        var result = 0;
        var intersection = Interval.Empty;
        Array.Sort(points, comparer);

        foreach (var point in points)
        {
            var interval = new Interval(point[0], point[1]);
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

public record struct Interval(int Start, int End)
{
    public static Interval Empty =>
        new Interval(int.MaxValue, int.MinValue);

    public bool IsEmpty => this.Start > this.End;

    public Interval GetIntersection(Interval other) => new(
        Start: Math.Max(this.Start, other.Start),
        End: Math.Min(this.End, other.End));
}