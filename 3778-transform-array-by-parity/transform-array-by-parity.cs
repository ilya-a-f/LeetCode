public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            if ((nums[i] &= 1) == 0)
            {
                (nums[i], nums[j]) = (nums[j], nums[i]);
                j += 1;
            }
        }

        return nums;
    }
}