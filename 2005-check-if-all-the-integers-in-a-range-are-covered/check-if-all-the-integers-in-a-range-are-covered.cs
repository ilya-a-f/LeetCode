public class Solution
{
    public bool IsCovered(int[][] ranges, int left, int right)
    {
        var nums = Enumerable.Range(left, right - left + 1);
        var sset = new SortedSet<int>(nums);

        foreach (var range in ranges)
            sset.GetViewBetween(range[0], range[1])
                .RemoveWhere(_ => true);

        return !sset.Any();
    }
}