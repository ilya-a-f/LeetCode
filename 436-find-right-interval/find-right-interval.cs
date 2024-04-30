public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var starts = Enumerable.Range(0, intervals.Length)
            .Select(i => new IvalIndex(intervals[i][0], i))
            .OrderBy(s => s.start)
            .ToArray();

        return Array.ConvertAll(intervals, ival =>
            FindRightInterval(starts, ival[1])?.index ?? -1);
    }

    private record struct IvalIndex(int start, int index) { };

    private IvalIndex? FindRightInterval(IvalIndex[] starts, int end)
    {
        var left = 0;
        var right = starts.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;            
            if (starts[mid].start >= end)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left < starts.Length ? starts[left] : null;
    }
}