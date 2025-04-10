public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var i = 0;
        var j = nums.Length - 1;

        while (i <= j)
        {
            if (i <= j && int.IsEvenInteger(nums[i]))
                nums[i++] = 0;
            else if (i <= j && int.IsOddInteger(nums[j]))
                nums[j--] = 1;
            else if (i <= j)
            {
                nums[i++] = 0;
                nums[j--] = 1;
            }
        }

        return nums;
    }
}