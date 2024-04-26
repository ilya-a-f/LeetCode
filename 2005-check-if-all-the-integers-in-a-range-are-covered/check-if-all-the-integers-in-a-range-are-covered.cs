public class Solution
{
    public bool IsCovered(int[][] ranges, int left, int right)
    {
        SortedSet<int> set = new(Enumerable.Range(left, right - left + 1));

        foreach (var range in ranges)
            set.GetViewBetween(range[0], range[1])
                .RemoveWhere(_ => true);

        return !set.Any();
    }
}