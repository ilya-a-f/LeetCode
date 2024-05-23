public class Solution
{
    public int Search(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var midBeforePivot = nums[mid] >= nums[0];
            var tgtBeforePivot = target >= nums[0];
            var cond1 = midBeforePivot == tgtBeforePivot && nums[mid] < target;
            var cond2 = midBeforePivot != tgtBeforePivot && midBeforePivot;

            if (cond1 || cond2)
                left = mid + 1;
            else
                right = mid;
        }

        return left < nums.Length && nums[left] == target ? left : -1;
    }
}