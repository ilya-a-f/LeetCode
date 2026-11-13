public class Solution
{
    public int MinimumSwaps(int[] nums)
    {
        var idxMin = 0;
        var idxMax = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] < nums[idxMin])
                idxMin = i;

            if (nums[i] >= nums[idxMax])
                idxMax = i;
        }

        var swaps = nums.Length - idxMax - 1;

        if (idxMin < idxMax)
            return idxMin + swaps;
        else if (idxMin > idxMax)
            return idxMin + swaps - 1;
        else
            return 0;
    }
}