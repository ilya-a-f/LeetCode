public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            nums[i] &= 1;

            if (nums[i] == 0)
            {
                (nums[i], nums[j]) = (nums[j], nums[i]);
                j += 1;
            }
        }

        return nums;
    }
}