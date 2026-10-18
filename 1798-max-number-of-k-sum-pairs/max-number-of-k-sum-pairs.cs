public class Solution
{
    public int MaxOperations(int[] nums, int k)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = 0;

        Array.Sort(nums);

        while (left < right)
        {
            var sum = nums[left] + nums[right];

            if (sum < k)
                left++;

            if (sum > k)
                right--;

            if (sum == k)
            {
                result++;
                right--;
                left++;
            }
        }

        return result;
    }
}