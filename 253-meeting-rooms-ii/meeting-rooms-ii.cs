public class Solution
{
    public int MinMeetingRooms(int[][] intervals)
    {
        var dict = new SortedDictionary<int, int>();

        foreach (var interval in intervals)
        {
            var left = interval[0];
            var right = interval[1];
            dict[left] = dict.GetValueOrDefault(left) + 1;
            dict[right] = dict.GetValueOrDefault(right) - 1;
        }

        var sum = 0;
        var values = new KeyValuePair<int, int>[dict.Count];
        dict.CopyTo(values, 0);
        return values.Max(kv => sum += kv.Value);
    }
}