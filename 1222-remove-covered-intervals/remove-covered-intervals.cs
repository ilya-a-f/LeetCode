public class Solution
{
    public int RemoveCoveredIntervals(int[][] intervals)
    {
        var ordered = intervals.OrderBy(i => (i[0], i[1])).ToArray();
        var curBeg = ordered[0][0];
        var curEnd = ordered[0][1];
        var result = 1;

        for (var i = 1; i < ordered.Length; i++)
        {
            var newBeg = ordered[i][0];
            var newEnd = ordered[i][1];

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