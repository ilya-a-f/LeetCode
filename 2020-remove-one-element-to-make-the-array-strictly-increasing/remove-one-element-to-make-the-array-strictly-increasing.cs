public class Solution
{
    public bool CanBeIncreasing(int[] nums)
    {
        var beg = 0;
        while (beg + 1 < nums.Length && nums[beg] < nums[beg + 1])
            beg += 1;

        var end = nums.Length - 1;
        while (end > 0 && nums[end - 1] < nums[end])
            end -= 1;

        // Console.WriteLine($"beg={beg} end={end}");

        if (end == 0 || beg == nums.Length - 1)
            return true;

        if (beg + 1 != end)
            return false;

        if (beg == 0 || end == nums.Length - 1)
            return true;

        if (nums[beg - 1] < nums[end] || nums[beg] < nums[end + 1])
            return true;

        return false;
    }
}