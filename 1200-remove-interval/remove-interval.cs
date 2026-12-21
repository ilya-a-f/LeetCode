public class Solution
{
    public IList<IList<int>> RemoveInterval(int[][] intervals, int[] toBeRemoved)
    {
        var result = new List<IList<int>>();

        foreach (var interval in intervals)
        {
            var a = interval[0];
            var b = interval[1];

            var beg1 = Math.Min(a, toBeRemoved[0]);
            var end1 = Math.Min(b, toBeRemoved[0]);

            var beg2 = Math.Max(a, toBeRemoved[1]);
            var end2 = Math.Max(b, toBeRemoved[1]);

            if (beg1 < end1)
                result.Add([beg1, end1]);

            if (beg2 < end2)
                result.Add([beg2, end2]);
        }

        return result;
    }
}