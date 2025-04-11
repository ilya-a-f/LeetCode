public class Solution
{
    public int MaxSum(int[] nums)
    {
        var set = new SortedSet<int>(nums);
        return set.Max < 0 ? set.Max : set.Sum(num => Math.Max(0, num));
    }
}