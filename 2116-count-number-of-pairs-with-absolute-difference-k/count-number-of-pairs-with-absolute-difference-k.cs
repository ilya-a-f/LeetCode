public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var lu = nums.ToLookup(num => num);

        return lu.Sum(p =>
            lu[p.Key - k].Count() * p.Count() +
            lu[p.Key + k].Count() * p.Count()) >> 1;
    }
}