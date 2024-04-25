public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var dl = nums.Length;
        var dr = nums.Length;
        var sl = nums.Select(n => n == key ? dl = 0 : dl += 1);
        var sr = nums.Reverse().Select(n => n == key ? dr = 0 : dr += 1);
        return Enumerable.Range(0, nums.Length)
            .Zip(sr.Reverse(), sl)
            .Where(d => Math.Min(d.Second, d.Third) <= k)
            .Select(d => d.First)
            .ToList();
    }
}