public class Solution
{
    public int LongestConsecutive(int[] nums)
    {
        var result = 0;
        var set = nums.ToHashSet();

        foreach (var num in set)
        {
            if (set.Contains(num - 1))
                continue;

            var count = 0;
            for (var i = num; set.Contains(i); i++)
                count += 1;
            
            result = Math.Max(result, count);
        }

        return result;
    }
}