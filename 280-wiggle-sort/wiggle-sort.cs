public class Solution
{
    public void WiggleSort(int[] nums)
    {
        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
                continue;

            var cmp = int.IsOddInteger(i) ? -1 : +1;

            if (Math.Sign(nums[i - 1] - nums[i]) != cmp)
                (nums[i], nums[i - 1]) = (nums[i - 1], nums[i]);
        }
    }
}