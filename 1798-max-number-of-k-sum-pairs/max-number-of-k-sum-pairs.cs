public class Solution
{
    public int MaxOperations(int[] nums, int k)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length - 1;
        var result = 0;

        while (left < right)
        {
            var sum = nums[left] + nums[right];

            if (sum == k)
            {
                left += 1;
                right -= 1;
                result += 1;
            }
            else if (sum > k)
            {
                right -= 1;
            }
            else if (sum < k)
            {
                left += 1;
            }
        }

        return result;
    }
}