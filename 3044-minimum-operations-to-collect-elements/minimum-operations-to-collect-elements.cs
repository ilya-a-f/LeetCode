public class Solution
{
    public int MinOperations(IList<int> nums, int k)
    {
        var set = Enumerable.Range(1, k).ToHashSet();
        return nums.Reverse().TakeWhile(num =>
        {
            return set.Remove(num) || set.Count != 0;
        }).Count();
    }
}