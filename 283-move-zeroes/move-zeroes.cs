public class Solution
{
    public void MoveZeroes(int[] nums)
    {
        var i = 0;

        for (var j = 0; j < nums.Length; j++)
            if (nums[j] != 0)
                nums[i++] = nums[j];

        Array.Fill(nums, 0, i, nums.Length - i);
    }
}