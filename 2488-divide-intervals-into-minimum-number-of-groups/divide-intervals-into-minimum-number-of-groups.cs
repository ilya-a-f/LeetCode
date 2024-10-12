public class Solution
{
    public int MinGroups(int[][] intervals)
    {
        var min = intervals.Min(interval => interval.Min());
        var max = intervals.Max(interval => interval.Max());
        var arr = new int[max - min + 2];

        foreach (var interval in intervals)
        {
            var left = interval[0];
            var right = interval[1] + 1;
            arr[left - min] += 1;
            arr[right - min] -= 1;
        }

        var sum = 0;
        return arr.Max(val => sum += val);
    }
}