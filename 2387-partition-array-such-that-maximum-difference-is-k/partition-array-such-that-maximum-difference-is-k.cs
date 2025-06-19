public class Solution
{
    public int PartitionArray(int[] nums, int k)
    {
        Array.Sort(nums);
        var first = - k - 1;
        var result = 0;

        foreach (var num in nums.Order())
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