public class Solution
{
    public int MinGroups(int[][] intervals)
    {
        var dict = new SortedDictionary<int, int>();

        foreach (var interval in intervals)
        {
            var left = interval[0];
            var right = interval[1] + 1;

            dict.TryAdd(left, 0);
            dict[left] += 1;
            dict.TryAdd(right, 0);
            dict[right] -= 1;
        }

        var result = 0;
        return dict.Values.Max(v => result += v);
    }
}