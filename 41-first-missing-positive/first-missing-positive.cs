public class Solution
{
    public int FirstMissingPositive(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            while (nums[i] != i + 1)
            {
                long j = nums[i] - 1;

                if (j < 0 || j >= nums.Length || nums[j] == nums[i])
                    break;

                // swap
                (nums[i], nums[j]) = (nums[j], nums[i]);
            }
        }

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] != i + 1)
                return i + 1;
        }

        return nums.Length + 1;
    }
}