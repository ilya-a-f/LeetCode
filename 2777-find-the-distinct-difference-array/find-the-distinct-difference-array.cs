public class Solution
{
    public int[] DistinctDifferenceArray(int[] nums)
    {
        var prefix = new HashSet<int>();
        var suffix = nums.GroupBy(num => num).ToDictionary(gr => gr.Key, gr => gr.Count());

        return Array.ConvertAll(nums, num =>
        {
            prefix.Add(num);
            if (--suffix[num] == 0)
                suffix.Remove(num);
            return prefix.Count - suffix.Keys.Count;
        });        
    }
}