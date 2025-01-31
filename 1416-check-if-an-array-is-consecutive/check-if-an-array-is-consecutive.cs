public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();

        for (var i = 0; i < nums.Length; i++)
        {
            while (nums[i] != i + min)
            {
                var j = nums[i] - min;

                if (j >= nums.Length || nums[j] == nums[i])
                    return false;

                // swap
                (nums[i], nums[j]) = (nums[j], nums[i]);
            }
        }

        return true;
    }
}