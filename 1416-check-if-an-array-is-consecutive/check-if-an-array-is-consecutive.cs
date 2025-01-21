public class Solution
{
    int mask = 1 << (sizeof(int) * 8 - 1);

    public bool IsConsecutive(int[] nums)
    {
        var result = true;
        var min = nums.Min();

        for (var i = 0; i < nums.Length && result; i++)
        {
            var idx = (nums[i] & ~mask) - min;

            if (idx < nums.Length && (nums[idx] & mask) == 0)
                nums[idx] |= mask;
            else
                result = false;
        }

        // restore input
        for (var i = 0; i < nums.Length; i++)
            nums[i] &= ~mask;

        return result;
    }
}