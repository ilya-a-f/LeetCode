public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dict = nums.ToLookup<int, int?>(num => num);

        return dict.Aggregate(0, (agg, p) => agg +
            dict[p.Key - k].Count() * p.Count() +
            dict[p.Key + k].Count() * p.Count(),
            agg => agg / 2);
    }
}