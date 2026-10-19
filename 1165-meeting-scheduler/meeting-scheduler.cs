public class Solution
{
    public IList<int> MinAvailableDuration(
        int[][] slots1, int[][] slots2, int duration)
    {
        Array.Sort(slots1, (a, b) => a[0] - b[0]);
        Array.Sort(slots2, (a, b) => a[0] - b[0]);

        for (int i = 0, j = 0; i < slots1.Length && j < slots2.Length;)
        {
            var beg = Math.Max(slots1[i][0], slots2[j][0]);
            var end = Math.Min(slots1[i][1], slots2[j][1]);

            if (beg + duration <= end)
                return [beg, beg + duration];

            if (slots1[i][1] < slots2[j][1])
                i++;
            else
                j++;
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