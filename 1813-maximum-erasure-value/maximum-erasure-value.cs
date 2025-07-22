public class Solution
{
    public int MaximumUniqueSubarray(int[] nums)
    {
        var result = 0;
        var current = 0;
        var unique = new HashSet<int>();

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            while (!unique.Add(nums[end]))
            {
                unique.Remove(nums[beg]);
                current -= nums[beg];
                beg += 1;
            }

            current += nums[end];
            result = Math.Max(result, current);
        }
        
        return result;
    }
}