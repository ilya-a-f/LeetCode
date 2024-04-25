public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var dl = nums.Length;
        var sl = Array.ConvertAll(nums, n => n == key ? dl = 0 : dl += 1);

        var dr = nums.Length;
        Array.Reverse(nums);
        var sr = Array.ConvertAll(nums, n => n == key ? dr = 0 : dr += 1);
        Array.Reverse(sr);

        return Enumerable.Range(0, nums.Length)
            .Where(i => Math.Min(sl[i], sr[i]) <= k)
            .ToList();
    }
}