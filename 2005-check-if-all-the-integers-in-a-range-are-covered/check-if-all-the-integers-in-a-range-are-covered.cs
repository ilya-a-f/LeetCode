public class Solution
{
    public bool IsCovered(int[][] ranges, int left, int right)
    {
        var integers = new SortedSet<int>(Enumerable.Range(left, right - left + 1));

        foreach (var range in ranges)
            integers.GetViewBetween(range[0], range[1])
                .RemoveWhere(_ => true);

        return integers.Count == 0;
    }
}