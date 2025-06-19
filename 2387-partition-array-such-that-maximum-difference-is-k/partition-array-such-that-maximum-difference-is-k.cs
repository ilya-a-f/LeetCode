public class Solution
{
    public int PartitionArray(int[] nums, int k)
    {
        Array.Sort(nums);
        var result = 1;

        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            if (nums[i] - nums[j] > k)
            {
                j = i;
                result += 1;
            }
        }

        return result;
    }
}