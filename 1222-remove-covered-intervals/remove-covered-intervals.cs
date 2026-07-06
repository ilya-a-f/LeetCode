public class Solution
{
    static readonly IComparer<int[]> comparer = Comparer<int[]>.Create(
        (a, b) => a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);

    public int RemoveCoveredIntervals(int[][] intervals)
    {
        Array.Sort(intervals, comparer);
        var curBeg = intervals[0][0];
        var curEnd = intervals[0][1];
        var result = 1;

        for (var i = 1; i < intervals.Length; i++)
        {
            var newBeg = intervals[i][0];
            var newEnd = intervals[i][1];

            //Console.WriteLine($"cur - ({curBeg}, {curEnd})");
            //Console.WriteLine($"new - ({newBeg}, {newEnd})");

            if (newBeg == curBeg && newEnd > curEnd)
            {
                curBeg = newBeg;
                curEnd = newEnd;
            }
            else if (newEnd > curEnd)
            {
                result += 1;
                curBeg = newBeg;
                curEnd = newEnd;
            }

            //Console.WriteLine($"result={result}\n");
        }

        return result;
    }
}