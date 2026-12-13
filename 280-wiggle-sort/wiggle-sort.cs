public class Solution
{
    public void WiggleSort(int[] nums)
    {
        var n = nums.Length;

        for (var i = 1; i < n; i++)
        {
            if (nums[i - 1] == nums[i])
                continue;

            var cmp = int.IsOddInteger(i) ? -1 : +1;

            if (Math.Sign(nums[i - 1] - nums[i]) != cmp)
                (nums[i - 1], nums[i]) = (nums[i], nums[i - 1]);
        }
    }
}