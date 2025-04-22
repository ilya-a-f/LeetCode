public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var i = 0;
        var j = nums.Length - 1;

        while (i <= j)
        {
            if (int.IsEvenInteger(nums[i]))
            {
                nums[i++] = 0;
            }
            else
            {
                nums[i] = nums[j];
                nums[j--] = 1;
            }
        }

        return nums;
    }
}