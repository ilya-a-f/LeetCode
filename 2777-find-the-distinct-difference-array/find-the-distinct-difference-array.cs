public class Solution
{
    public int[] DistinctDifferenceArray(int[] nums)
    {
        var prefix = new Dictionary<int, int>();
        var suffix = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            suffix.TryAdd(num, 0);
            suffix[num]++;
        }

        var diff = Array.ConvertAll(nums, num =>
        {
            prefix.TryAdd(num, 0);
            prefix[num]++;

            if (--suffix[num] == 0)
                suffix.Remove(num);

            return prefix.Count - suffix.Count;
        });
        
        return diff;
    }
}