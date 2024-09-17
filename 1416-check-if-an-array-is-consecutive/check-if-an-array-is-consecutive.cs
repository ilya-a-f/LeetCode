public class Solution
{
    const int mark = 1_000_000_000;

    public bool IsConsecutive(int[] nums)
    {
        var result = true;
        var min = nums.Min();

        foreach (var num in nums)
        {
            var idx = (num >= mark ? num - mark : num) - min;

            if (idx < 0 || idx >= nums.Length || nums[idx] >= mark)
            {
                result = false;
                break;
            }

            nums[idx] += mark;
        }

        foreach (ref var num in nums.AsSpan())
            if (num >= mark)
                num -= mark;

        return result;
    }
}