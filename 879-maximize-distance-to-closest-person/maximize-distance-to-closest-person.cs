public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var maxEmpty = 0;
        var curEmpty = 0;
        int? firstEmpty = null;

        foreach (var seat in seats)
        {
            firstEmpty ??= seat == 1 ? curEmpty : null;
            curEmpty = seat == 0 ? curEmpty + 1 : 0;
            maxEmpty = Math.Max(curEmpty, maxEmpty);
        }

        var arr = new[] { firstEmpty ?? int.MinValue, (maxEmpty + 1) / 2, curEmpty };
        return arr.Max();
    }
}