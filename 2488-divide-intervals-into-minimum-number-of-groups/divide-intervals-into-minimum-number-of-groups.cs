public class Solution
{
    public int MinGroups(int[][] intervals)
    {
        var dict = new SortedDictionary<int, int>();

        foreach (var interval in intervals)
        {
            var left = interval[0];
            var right = interval[1] + 1;
            dict[left] = dict.GetValueOrDefault(left) + 1;
            dict[right] = dict.GetValueOrDefault(right) - 1;
        }

        var sum = 0;
        var arr = new KeyValuePair<int, int>[dict.Count];
        dict.CopyTo(arr, 0);
        return arr.Max(kv => sum += kv.Value);
    }
}