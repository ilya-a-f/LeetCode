public class Solution
{
    public int KEmptySlots(int[] bulbs, int k)
    {
        var n = bulbs.Length;
        var starts = new SortedSet<int>();
        var ends = new Dictionary<int, int>();
        starts.Add(0);
        ends.Add(0, n);

        for (var i = 0; i < n; i++)
        {
            var bulb = bulbs[i];
            var start = starts.GetViewBetween(0, bulb).Max;
            var end = ends.GetValueOrDefault(start);

            if (TryCreateSlot(start, bulb - 1))
                return i + 1;

            if (TryCreateSlot(bulb, end))
                return i + 1;
        }

        return -1;

        bool TryCreateSlot(int start, int end)
        {
            if (start > end)
                return false;

            starts.Add(start);
            ends[start] = end;
            
            return end - start == k && start != 0 && end != n;
        }
    }
}