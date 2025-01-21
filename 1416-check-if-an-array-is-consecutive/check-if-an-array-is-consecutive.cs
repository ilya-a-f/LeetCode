public class Solution
{
    int mark = 1 << (sizeof(int) * 8 - 1);

    public bool IsConsecutive(int[] nums)
    {
        var result = true;
        var min = nums.Min();

        for (var i = 0; i < nums.Length && result; i++)
        {
            var idx = (nums[i] & ~mark) - min;

            if (idx >= nums.Length || ((nums[idx] ^= mark) & mark) == 0)
            {
                result = false;
            }
        }

        for (var i = 0; i < nums.Length; i++)
            nums[i] &= ~mark;

        return result;
    }
}