public class Solution
{
    public int MinimumSwaps(int[] nums)
    {
        var min = nums.IndexOf(nums.Min());
        var max = nums.LastIndexOf(nums.Max());
        var swaps = nums.Length - max - 1;

        if (min < max)
            return min + swaps;
        else if (min > max)
            return min + swaps - 1;
        else
            return 0;
    }
}