public class Solution
{
    public int MinOperations(IList<int> nums, int k)
    {
        var set = Enumerable.Range(1, k).ToHashSet();
        return nums.Reverse().TakeWhile(num =>
        {
            var res = set.Count != 0;
            set.Remove(num);
            return res;
        }).Count();
    }
}