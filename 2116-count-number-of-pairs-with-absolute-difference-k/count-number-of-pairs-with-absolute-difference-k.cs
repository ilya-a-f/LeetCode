public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var d = nums.ToLookup(n => n);

        return d.Sum(p =>
            d[p.Key - k].Count() * p.Count() +
            d[p.Key + k].Count() * p.Count()) / 2;
    }
}