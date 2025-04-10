public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var i = 0;
        var j = nums.Length - 1;

        while (i <= j)
        {
            while (i <= j && int.IsEvenInteger(nums[i]))
                nums[i++] = 0;
            
            while (i <= j && int.IsOddInteger(nums[j]))
                nums[j--] = 1;
            
            if (i <= j)
            {
                nums[i++] = 0;
                nums[j--] = 1;
            }
        }

        return nums;
    }
}