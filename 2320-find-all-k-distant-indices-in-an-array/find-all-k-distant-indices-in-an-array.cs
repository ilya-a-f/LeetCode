public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var dl = nums.Length;
        var dr = nums.Length;
        var sl = nums.Select(n => n == key ? dl = 0 : dl += 1).ToArray();
        var sr = nums.Reverse().Select(n => n == key ? dr = 0 : dr += 1).Reverse().ToArray();
        return Enumerable.Range(0, nums.Length)
            .Where(i => Math.Min(sl[i], sr[i]) <= k)
            .ToList();
    }
}