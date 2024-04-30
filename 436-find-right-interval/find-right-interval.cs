public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var starts = Enumerable.Range(0, intervals.Length)
            .Select(i => new StartIndex(intervals[i][0], i))
            .OrderBy(s => s.Start)
            .ToArray();

        return Array.ConvertAll(intervals, interval =>
            FindRightIntervalIndex(starts, interval[1]));
    }

    private record struct StartIndex(int Start, int Index) { };

    private int FindRightIntervalIndex(StartIndex[] starts, int end)
    {
        var left = 0;
        var right = starts.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;            

            if (starts[mid].Start >= end)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left < starts.Length ? starts[left].Index : -1;
    }
}