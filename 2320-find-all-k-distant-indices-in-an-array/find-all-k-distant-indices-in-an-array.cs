public class Solution
{
    public IList<int> FindKDistantIndices(int[] nums, int key, int k)
    {
        var distL = FindDistance(nums, nums.Length);

        Array.Reverse(nums);
        var distR = FindDistance(nums, nums.Length);
        Array.Reverse(distR);

        return Enumerable.Range(0, nums.Length)
            .Where(i => Math.Min(distL[i], distR[i]) <= k)
            .ToList();
        
        int[] FindDistance(int[] nums, int dist) =>
            Array.ConvertAll(nums, n => n == key ? dist = 0 : dist += 1);
    }
}