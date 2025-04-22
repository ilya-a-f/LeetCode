public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var j = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            nums[i] &= 1;

            if (nums[i] == 0)
            {
                nums[i] = nums[j];
                nums[j++] = 0;
            }
        }

        return nums;
    }
}