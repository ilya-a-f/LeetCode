public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var sum = 0;
        var dict = new Dictionary<int, int>() { [0] = -1 };

        return nums
            .Select(num => (sum += num) % k)
            .Where((s, i) => !dict.TryAdd(s, i) && i - dict[s] >= 2)
            .Any();
    }
}