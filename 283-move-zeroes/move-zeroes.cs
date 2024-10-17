public class Solution
{
    public void MoveZeroes(int[] nums)
    {
        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            if (nums[i] != 0 && i != j++)
            {
                nums[j - 1] = nums[i];
                nums[i] = 0;
            }
        };
    }
}