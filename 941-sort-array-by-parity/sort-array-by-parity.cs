public class Solution
{
    public int[] SortArrayByParity(int[] nums)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left < right)
        {
            if (int.IsEvenInteger(nums[left]))
            {
                left += 1;
            }
            else if (int.IsOddInteger(nums[right]))
            {
                right -= 1;
            }
            else
            {
                var tmp = nums[left];
                nums[left] = nums[right];
                nums[right] = tmp;
                left += 1;
                right -= 1;
            }
        }

        return nums;
    }
}