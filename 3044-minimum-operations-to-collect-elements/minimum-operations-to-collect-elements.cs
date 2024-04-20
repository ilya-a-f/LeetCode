public class Solution
{
    HashSet<int> s = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .TakeWhile(n => s.Count < k && (n > k || s.Add(n) || true))
        .Count();
}