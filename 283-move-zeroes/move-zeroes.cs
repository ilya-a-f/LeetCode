public class Solution
{
    public void MoveZeroes(int[] nums)
    {
        var slow = 0;

        for (var fast = 0; fast < nums.Length; fast++)
        {
            if (nums[fast] != 0)
            {
                if (fast != slow)
                    (nums[slow], nums[fast]) = (nums[fast], nums[slow]);

                slow++;
            }
        }
    }
}