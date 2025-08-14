public class Solution
{
    public int MinConnectedGroups(int[][] intervals, int k)
    {
        var merged = MergeIntervals(intervals);
        var result = merged.Count;
        var groups = 0;

        for (int left = 0, right = 0; right < merged.Count; right++)
        {
            var maxEnd = merged[right].Start - k;
            groups += 1;

            for (; merged[left].End < maxEnd; left++)
                groups -= 1;

            result = Math.Min(result, merged.Count - groups + 1);
        }

        return result;
    }

    public List<Interval> MergeIntervals(int[][] intervals)
    {
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
        var merged = new List<Interval>();

        foreach (var interval in intervals)
        {
            var current = new Interval(interval);

            if (merged.Count == 0 || !current.IsOverlapping(merged[^1]))
                merged.Add(current);
            else
                merged[^1] = merged[^1].Merge(current);
        }

        return merged;
    }
}

public readonly record struct Interval(int Start, int End)
{
    public Interval(int[] point) : this(point[0], point[1]) { }

    public bool IsOverlapping(Interval other) =>
        this.Start <= other.End && other.Start <= this.End;

    public Interval Merge(Interval other) => new(
        Start: Math.Min(this.Start, other.Start),
        End: Math.Max(this.End, other.End));
}