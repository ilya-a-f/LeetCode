public class Solution
{
    public int[] DistinctDifferenceArray(int[] nums)
    {
        var prefix = new Dictionary<int, int>();
        var suffix = nums.GroupBy(num => num)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        var diff = Array.ConvertAll(nums, num =>
        {
            prefix.TryAdd(num, 0);
            prefix[num] += 1;

            if ((suffix[num] -= 1) == 0)
                suffix.Remove(num);

            return prefix.Keys.Count - suffix.Keys.Count;
        });
        
        return diff;
    }
}