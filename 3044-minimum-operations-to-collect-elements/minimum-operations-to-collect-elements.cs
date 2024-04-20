public class Solution
{
    HashSet<int> set = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .TakeWhile(_ => set.Count < k)
        .Select(num => num <= k && set.Add(num))
        .Count();
}