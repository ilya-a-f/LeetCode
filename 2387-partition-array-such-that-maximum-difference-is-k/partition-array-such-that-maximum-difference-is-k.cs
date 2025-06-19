public class Solution
{
    public int PartitionArray(int[] nums, int k)
    {
        Array.Sort(nums);
        var first = nums[0];
        var result = 1;

        foreach (var num in nums)
        {
            if (num - first > k)
            {
                first = num;
                result += 1;
            }
        }

        return result;
    }
}