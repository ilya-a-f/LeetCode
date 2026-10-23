public class Solution
{
    public void NextPermutation(int[] nums)
    {
        var i = nums.Length - 2;
        var j = nums.Length - 1;

        for (; i >= 0 && nums[i] >= nums[i + 1]; i--);

        if (i == -1)
        {
            Array.Reverse(nums);
            return;
        }

        for (; j > i && nums[j] <= nums[i]; j--);

        (nums[i], nums[j]) = (nums[j], nums[i]);
        Array.Reverse(nums, i + 1, nums.Length - i - 1);
    }
}