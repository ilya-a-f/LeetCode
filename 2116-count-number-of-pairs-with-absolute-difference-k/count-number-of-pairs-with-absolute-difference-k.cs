public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var dict = nums.GroupBy(num => num).ToDictionary(gr => gr.Key, gr => gr.Count());
        return dict.Aggregate(0, (agg, p) => agg +
            dict.GetValueOrDefault(p.Key - k) * p.Value +
            dict.GetValueOrDefault(p.Key + k) * p.Value,
            agg => agg / 2);
    }
}