public class Solution
{
    public int MinGroups(int[][] intervals)
    {
        var arr = new int[1_000_002];

        foreach (var interval in intervals)
        {
            var left = interval[0];
            var right = interval[1] + 1;
            arr[left] += 1;
            arr[right] -= 1;
        }

        var sum = 0;
        return arr.Max(val => sum += val);
    }
}