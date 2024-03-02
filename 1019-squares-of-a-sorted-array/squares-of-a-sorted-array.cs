public class Solution
{
    public int[] SortedSquares(int[] nums)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = new int[nums.Length];
        var current = nums.Length - 1;
        
        while (left <= right)
        {
            if (Math.Abs(nums[left]) > Math.Abs(nums[right]))
            {
                result[current] = nums[left] * nums[left];
                left += 1;
                current -= 1;
            }
            else
            {
                result[current] = nums[right] * nums[right];
                right -= 1;
                current -= 1;
            }             
        }
        
        return result;
    }
}