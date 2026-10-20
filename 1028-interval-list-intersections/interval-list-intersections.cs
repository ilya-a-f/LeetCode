public class Solution
{
    public int[][] IntervalIntersection(int[][] firstList, int[][] secondList)
    {
        var s1 = firstList.AsSpan();
        var s2 = secondList.AsSpan();
        var result = new List<int[]>();

        while (!s1.IsEmpty && !s2.IsEmpty)
        {
            var maxStart = Math.Max(s1.Start, s2.Start);
            var minEnd = Math.Min(s1.End, s2.End);

            if (maxStart <= minEnd)
                result.Add([maxStart, minEnd]);

            if (s1.End == minEnd)
                s1 = s1.Slice(1);

            if (s2.End == minEnd)
                s2 = s2.Slice(1);
        }

        return result.ToArray();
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