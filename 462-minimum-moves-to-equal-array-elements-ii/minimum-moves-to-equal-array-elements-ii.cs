public class Solution
{
    public int MinMoves2(int[] nums)
    {
        Array.Sort(nums);
        var mid = nums[nums.Length / 2];
        return nums.Sum(num => Math.Abs(mid - num));
    }
}