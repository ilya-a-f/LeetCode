public class Solution
{
    public IList<int> MinAvailableDuration(
        int[][] slots1, int[][] slots2, int duration)
    {
        bool isValid(int[] slot) =>
            slot[1] - slot[0] >= duration;

        var s1 = slots1.Where(isValid).ToArray().AsSpan();
        var s2 = slots2.Where(isValid).ToArray().AsSpan();

        s1.Sort((a, b) => a[0] - b[0]);
        s2.Sort((a, b) => a[0] - b[0]);

        while (!s1.IsEmpty && !s2.IsEmpty)
        {
            var maxStart = Math.Max(s1.Start, s2.Start);
            var minEnd = Math.Min(s1.End, s2.End);

            if (minEnd >= maxStart + duration)
                return [maxStart, maxStart + duration];

            if (s1.End < s2.End)
                s1 = s1.Slice(1);
            else
                s2 = s2.Slice(1);
        }

        return [];
    }
}

public static class Extensions
{
    extension (Span<int[]> span)
    {
        public int Start => span[0][0];
        public int End   => span[0][1];
    }
}