public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();

        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i] - min;

            if (i == j)
                i += 1;
            else if (j >= nums.Length || nums[j] == nums[i])
                return false;
            else
                (nums[i], nums[j]) = (nums[j], nums[i]);
        }

        return true;
    }
}