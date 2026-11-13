public class Solution
{
    public int MinimumSwaps(int[] nums)
    {
        var (idxMin, idxMax) = (0, 0);

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] < nums[idxMin])
                idxMin = i;

            if (nums[i] >= nums[idxMax])
                idxMax = i;
        }

        var minSwaps = idxMin - idxMax + nums.Length;
        return minSwaps + (idxMin <= idxMax ? -1 : -2);
    }
}