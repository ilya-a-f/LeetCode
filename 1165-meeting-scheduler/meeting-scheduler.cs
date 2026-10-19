public class Solution
{
    public IList<int> MinAvailableDuration(
        int[][] slots1, int[][] slots2, int duration)
    {
        var s1 = slots1.AsSpan();
        var s2 = slots2.AsSpan();

        s1.Sort((a, b) => a[0] - b[0]);
        s2.Sort((a, b) => a[0] - b[0]);

        int i = 0, j = 0; // use index pointers instead of repeated Span.Slice() to avoid re-creating Span structs each loop

        while (i < s1.Length && j < s2.Length)
        {
            var slot1 = s1[i]; // cache current interval once per iteration
            var slot2 = s2[j];

            var beg = Math.Max(slot1[0], slot2[0]);
            var end = Math.Min(slot1[1], slot2[1]);

            if (beg + duration <= end)
                return [beg, beg + duration];

            // advance pointer of the interval ending first (direct comparison, no extension-property indirection)
            if (slot1[1] < slot2[1])
                i++;
            else
                j++;
        }

        return [];
    }
}