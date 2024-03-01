public class Solution
{
    public int SmallestRangeI(int[] nums, int k)
    {
        var min = nums.Min(num => num + k);
        var max = nums.Max(num => num - k);
        return int.Clamp(max - min, 0, int.MaxValue);
    }
}