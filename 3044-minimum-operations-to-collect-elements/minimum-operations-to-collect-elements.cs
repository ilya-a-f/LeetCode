public class Solution
{
    public int MinOperations(IList<int> nums, int k)
    {
        var set = Enumerable.Range(1, k).ToHashSet();
        return nums.Reverse()
            .Select(num => set.Remove(num))
            .TakeWhile(_ => set.Count != 0)
            .Count() + 1;
    }
}