public class Solution
{
    public int MinConnectedGroups(int[][] intervals, int k)
    {
        int maxGroups = 0, curGroups = 0;
        var merged = GetMergedIntervals();

        for (int left = 0, right = 0; right < merged.Count; right++)
        {
            curGroups += 1;
            var maxEnd = merged[right].Start - k;

            while (merged[left].End < maxEnd)
            {
                curGroups -= 1;
                left++;
            }

            maxGroups = Math.Max(curGroups, maxGroups);
        }

        return merged.Count - maxGroups + 1;

        List<Interval> GetMergedIntervals()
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
}

public readonly record struct Interval(int Start, int End)
{
    public Interval(int[] point) : this(point[0], point[1]) { }

    public bool IsEmpty => this.Start > this.End;

    public bool IsOverlapping(Interval other) =>
        this.Start <= other.End && other.Start <= this.End;

    public Interval Merge(Interval other) => new(
        Start: Math.Min(this.Start, other.Start),
        End: Math.Max(this.End, other.End));
}