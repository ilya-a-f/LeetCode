public class Solution
{
    public int PartitionArray(int[] nums, int k)
    {
        Array.Sort(nums);
        var first = null as int?;
        var result = 0;

        foreach (var num in nums)
        {
            if (num - first <= k)
                continue;
            
            first = num;
            result += 1;
        }

        return result;
    }
}