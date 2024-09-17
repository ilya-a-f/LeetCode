public class Solution
{
    const int mark = 1_000_000_000;

    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();

        foreach (var num in nums)
        {
            var idx = (num >= mark ? num - mark : num) - min;

            if (idx < 0 || idx >= nums.Length || nums[idx] >= mark)
                return false;

            nums[idx] += mark;
        }

        return true;
    }
}