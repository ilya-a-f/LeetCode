public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var u = nums.ToLookup(num => num);

        return u.Sum(g =>
            u[g.Key - k].Count() * g.Count() +
            u[g.Key + k].Count() * g.Count()) / 2;
    }
}