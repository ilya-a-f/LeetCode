public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var ivals = Enumerable.Range(0, intervals.Length)
            .Select(i => new Interval(intervals[i][0], intervals[i][1], i))
            .OrderBy(s => s.Start)
            .ToArray();

        return Array.ConvertAll(intervals, ival =>
            FindRightInterval(ivals, ival[1])?.Index ?? -1);
    }

    private record struct Interval(int Start, int End, int Index) { };

    private Interval? FindRightInterval(Interval[] ivals, int end)
    {
        var left = 0;
        var right = ivals.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;            

            if (ivals[mid].Start >= end)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left < ivals.Length ? ivals[left] : null;
    }
}