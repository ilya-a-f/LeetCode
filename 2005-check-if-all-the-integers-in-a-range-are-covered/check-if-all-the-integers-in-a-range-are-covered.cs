public class Solution
{
    public bool IsCovered(int[][] ranges, int left, int right)
    {
        SortedSet<int> ints = new(Enumerable.Range(left, right - left + 1));

        foreach (var range in ranges)
            ints.GetViewBetween(range[0], range[1])
                .RemoveWhere(_ => true);

        return !ints.Any();
    }
}