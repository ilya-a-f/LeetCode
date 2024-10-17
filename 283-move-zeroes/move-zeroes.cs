public class Solution
{
    public void MoveZeroes(int[] nums)
    {
        for (int i = 0, j = 0; i < nums.Length; i++, j++)
        {
            while (j < nums.Length && nums[j] == 0)
                j++;
            
            nums[i] = nums.ElementAtOrDefault(j);
        }
    }
}