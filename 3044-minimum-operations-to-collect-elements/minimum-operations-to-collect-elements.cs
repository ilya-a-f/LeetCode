public class Solution
{
    HashSet<int> set = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .Select(num => num <= k && set.Add(num))
        .TakeWhile(_ => set.Count < k)
        .Count() + 1;
}