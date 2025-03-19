public class Solution
{
    static readonly IComparer<int[]> comparer =
        Comparer<int[]>.Create((a, b) => Math.Sign(a[0] - b[0]));

    public int FindMinArrowShots(int[][] points)
    {
        var result = 0;
        var intersection = Interval.Empty;
        
        Array.Sort(points, comparer);

        foreach (var point in points)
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

public record struct Interval(int Start, int End)
{
    public static Interval FromPoint(int[] point) =>
        new Interval(point[0], point[1]);

    public static Interval Empty =>
        new Interval(int.MaxValue, int.MinValue);

    public bool IsEmpty => this.Start > this.End;

    public Interval GetIntersection(Interval other) => new(
        Start: Math.Max(this.Start, other.Start),
        End: Math.Min(this.End, other.End));
}