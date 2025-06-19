public class Solution
{
    public int PartitionArray(int[] nums, int k)
    {
        Array.Sort(nums);
        var min = nums[0];
        var result = 1;

        foreach (var num in nums)
        {
            if (num - min > k)
            {
                min = num;
                result++;
            }
        }

        return result;
    }
}