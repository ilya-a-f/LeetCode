public class Solution
{
    public record struct IvalIndex(int start, int index) { };

    public int[] FindRightInterval(int[][] intervals)
    {
        var start2index = Enumerable.Range(0, intervals.Length)
            .Select(i => new IvalIndex(intervals[i][0], i))
            .OrderBy(s => s.start)
            .ToArray();

        return intervals.Select(ival => ival[1]).Select(end =>
        {
            var ival = BinarySearch(start2index, j => start2index[j].start >= end);
            return ival?.index ?? -1;
        }).ToArray();
    }

    public IvalIndex? BinarySearch(IvalIndex[] arr, Predicate<int> predicate)
    {
        var left = 0;
        var right = arr.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (predicate(mid))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left < arr.Length ? arr[left] : null;
    }
}