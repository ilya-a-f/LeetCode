public class Solution
{
    HashSet<int> collection = new();

    public int MinOperations(IList<int> nums, int k) => nums
        .Reverse()
        .TakeWhile(num => collection.Count < k)
        .Select(num => num <= k && collection.Add(num))
        .Count();
}