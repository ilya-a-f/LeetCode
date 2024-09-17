public class Solution
{
    const int mark = 1_000_000_000;

    public bool IsConsecutive(int[] nums)
    {
        var result = true;
        var min = int.MaxValue;
        foreach (var num in nums)
            if (min > num)
                min = num;

        foreach (var num in nums)
        {
            var idx = num - (num >= mark ? mark : 0) - min;

            if (idx >= nums.Length || nums[idx] >= mark)
            {
                result = false;
                break;
            }

            nums[idx] += mark;
        }

        /*
        // restore array
        foreach (ref var num in nums.AsSpan())
            if (num >= mark)
                num -= mark;
        */

        return result;
    }
}