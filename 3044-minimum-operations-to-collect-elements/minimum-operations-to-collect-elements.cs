public class Solution
{
    HashSet<int> s = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .Select(n => n <= k && s.Add(n))
        .TakeWhile(_ => s.Count < k)
        .Count() + 1;
}